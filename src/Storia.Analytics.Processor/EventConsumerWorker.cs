using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

using Confluent.Kafka;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using Storia.Analytics.Processor.Abstractions;
using Storia.Analytics.Processor.Models;
using Storia.Analytics.Processor.Services;

namespace Storia.Analytics.Processor;

/// <summary>
/// A high-performance background worker responsible for consuming analytics events from Kafka,
/// batching them, and coordinating their ETL (Extract, Transform, Load) pipeline.
/// </summary>
/// <remarks>
/// This worker employs a "Consume-then-Process" architecture using a bounded <see cref="Channel{T}"/>.
/// 1. A producer task reads from Kafka as fast as possible and writes to the channel.
/// 2. A consumer task reads from the channel, accumulates a batch, and processes it.
/// This decoupling allows the Kafka consumer to maintain high throughput even if the database write is momentarily slow.
/// </remarks>
public class EventConsumerWorker : BackgroundService
{
    private readonly ILogger<EventConsumerWorker> _logger;
    private readonly IConfiguration _configuration;
    private readonly IServiceProvider _serviceProvider;
    private readonly Channel<ConsumeResult<Ignore, string>> _channel;

    // --- Configuration for Batching ---
    /// <summary>
    /// The maximum number of events to process in a single database transaction.
    /// </summary>
    private const int MaxBatchSize = 1000;

    /// <summary>
    /// The maximum time to wait for a batch to fill before processing whatever is available.
    /// </summary>
    private static readonly TimeSpan BatchTimeout = TimeSpan.FromSeconds(5);

    /// <summary>
    /// Initializes a new instance of the <see cref="EventConsumerWorker"/> class.
    /// </summary>
    /// <param name="logger">Logger for diagnostic output.</param>
    /// <param name="configuration">Application configuration for Kafka settings.</param>
    /// <param name="serviceProvider">Service provider for creating processing scopes.</param>
    public EventConsumerWorker(ILogger<EventConsumerWorker> logger, IConfiguration configuration, IServiceProvider serviceProvider)
    {
        _logger = logger;
        _configuration = configuration;
        _serviceProvider = serviceProvider;

        // Bounded channel provides backpressure. If processing is too slow, the consumer will pause.
        var channelOptions = new BoundedChannelOptions(MaxBatchSize * 2)
        {
            FullMode = BoundedChannelFullMode.Wait,
            SingleReader = true,
            SingleWriter = true
        };
        _channel = Channel.CreateBounded<ConsumeResult<Ignore, string>>(channelOptions);
    }

    /// <inheritdoc/>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Starting analytics event processing pipeline...");

        // Fork the pipeline into two concurrent paths.
        var consumerTask = Task.Run(() => ConsumeFromKafka(stoppingToken), stoppingToken);
        var processorTask = Task.Run(() => ProcessBatches(stoppingToken), stoppingToken);

        // Wait for either to complete (or fail).
        await Task.WhenAny(consumerTask, processorTask);

        _logger.LogInformation("Analytics event processing pipeline stopped.");
    }

    /// <summary>
    /// Continuously polls Kafka and writes raw messages to the internal channel.
    /// </summary>
    /// <performance>
    /// Running in a tight loop. Designed to saturate the network I/O.
    /// </performance>
    private async Task ConsumeFromKafka(CancellationToken stoppingToken)
    {
        var consumerConfig = new ConsumerConfig
        {
            BootstrapServers = _configuration["Kafka:BootstrapServers"],
            GroupId = _configuration["Kafka:GroupId"] ?? "storia-analytics-processor-group",
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false, // We commit offsets manually after successful DB write.
            StatisticsIntervalMs = 30000
        };

        using var consumer = new ConsumerBuilder<Ignore, string>(consumerConfig)
            .SetStatisticsHandler((_, json) => _logger.LogDebug($"Kafka Consumer Stats: {json}"))
            .Build();

        consumer.Subscribe("storia.analytics.events.all");
        _logger.LogInformation("Subscribed to Kafka topic 'storia.analytics.events.all'.");

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                // Blocking call, but cancellable.
                var consumeResult = consumer.Consume(stoppingToken);

                // Backpressure point: WriteAsync will await if the channel is full.
                await _channel.Writer.WriteAsync(consumeResult, stoppingToken);
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Kafka consumption is stopping.");
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, "A fatal error occurred in the Kafka consumer loop.");
        }
        finally
        {
            _channel.Writer.Complete();
            consumer.Close();
        }
    }

    /// <summary>
    /// Reads from the channel, forms batches, and delegates to the ETL logic.
    /// </summary>
    private async Task ProcessBatches(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested && !(_channel.Reader.Completion.IsCompleted))
        {
            var batch = new List<ConsumeResult<Ignore, string>>(MaxBatchSize);
            var timer = new CancellationTokenSource(BatchTimeout);

            try
            {
                // 1. Wait for at least one message (with timeout).
                var firstResult = await _channel.Reader.ReadAsync(timer.Token);
                batch.Add(firstResult);

                // 2. Greedily fill the rest of the batch without waiting.
                while (batch.Count < MaxBatchSize && _channel.Reader.TryRead(out var consumeResult))
                {
                    batch.Add(consumeResult);
                }

                await ProcessSingleBatch(batch, stoppingToken);
            }
            catch (OperationCanceledException) when (timer.IsCancellationRequested)
            {
                // Timeout fired, process whatever we have.
                if (batch.Any())
                {
                    _logger.LogInformation("Batch timeout reached. Processing a partial batch of {BatchSize} events.", batch.Count);
                    await ProcessSingleBatch(batch, stoppingToken);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("Processing loop is stopping.");
                break;
            }
            catch (ChannelClosedException)
            {
                _logger.LogInformation("Channel has been closed. Exiting processing loop.");
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while reading from the channel.");
                await Task.Delay(1000, stoppingToken); // Backoff to prevent busy loop on error.
            }
        }
    }

    /// <summary>
    /// Executes the ETL pipeline for a single batch of messages.
    /// </summary>
    /// <param name="batch">The batch of Kafka messages.</param>
    /// <remarks>
    /// Guarantees "at-least-once" delivery. Offsets are committed only after successful DB persistence.
    /// If the process crashes during this method, the batch will be re-consumed on restart.
    /// </remarks>
    private async Task ProcessSingleBatch(List<ConsumeResult<Ignore, string>> batch, CancellationToken stoppingToken)
    {
        // Create a scope per batch to resolve scoped services (Repository, Hydrator).
        await using var scope = _serviceProvider.CreateAsyncScope();
        var repository = scope.ServiceProvider.GetRequiredService<IAnalyticsRepository>();
        var dlqService = scope.ServiceProvider.GetRequiredService<IDlqService>();
        var hydrator = scope.ServiceProvider.GetRequiredService<EventHydrator>();

        var envelopes = new List<AnalyticsEventEnvelope>();
        var poisonMessages = new List<(string, Exception)>();

        // Phase 1: Deserialization (CPU Bound)
        foreach (var consumeResult in batch)
        {
            try
            {
                var envelope = JsonSerializer.Deserialize<AnalyticsEventEnvelope>(consumeResult.Message.Value);
                if (envelope == null) throw new JsonException("Deserialized envelope is null.");
                envelopes.Add(envelope);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to deserialize message. Marking as poison.");
                poisonMessages.Add((consumeResult.Message.Value, ex));
            }
        }

        // Phase 2: Transformation (CPU Bound)
        var (salesToInsert, rawEventsToInsert) = hydrator.HydrateBatch(envelopes);

        try
        {
            // Phase 3: Loading (I/O Bound)
            // Perform inserts in parallel where possible, but treat as a single logical unit.
            var rawInsertTask = rawEventsToInsert.Any()
                ? repository.BulkInsertRawEventsAsync(rawEventsToInsert, stoppingToken)
                : Task.CompletedTask;

            var salesInsertTask = salesToInsert.Any()
                ? repository.BulkInsertFactSalesAsync(salesToInsert, stoppingToken)
                : Task.CompletedTask;

            await Task.WhenAll(rawInsertTask, salesInsertTask);

            // Phase 4: Error Handling (Side-effect)
            // Only publish to DLQ if the main batch succeeded, to avoid partial state.
            if (poisonMessages.Any())
            {
                foreach (var (msg, ex) in poisonMessages)
                {
                    await dlqService.PublishAsync(msg, ex);
                }
            }

            // Phase 5: Commit (State Change)
            // Commit the highest offsets for the processed batch.
            // Note: We create a transient consumer just for committing to avoid threading issues with the main loop consumer.
            // Ideally, the main loop consumer should handle commits via a command channel, but this is a pragmatic simplified approach.
            using var consumer = new ConsumerBuilder<Ignore, string>(new ConsumerConfig
            {
                GroupId = _configuration["Kafka:GroupId"],
                BootstrapServers = _configuration["Kafka:BootstrapServers"]
            }).Build();

            consumer.Commit(batch.Select(r => r.TopicPartitionOffset));

            _logger.LogInformation("Successfully processed and committed batch of {BatchSize} messages.", batch.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to insert batch into data warehouse. The batch will be retried on next consumer start.");
            // NO COMMIT: This ensures the batch is replayed.
        }
    }
}
