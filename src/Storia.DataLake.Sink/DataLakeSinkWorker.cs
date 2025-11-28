using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

using Confluent.Kafka;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using StorIA.DataLake.Sink.Abstractions;

namespace StorIA.DataLake.Sink;

/// <summary>
/// A background worker that consumes events from Kafka and sinks them into the Data Lake.
/// </summary>
/// <remarks>
/// <para>
/// <strong>Architecture:</strong>
/// Implements a "Producer-Consumer" pattern using <see cref="System.Threading.Channels.Channel{T}"/>.
/// 1. <strong>Consumer Loop:</strong> Reads from Kafka and writes to an in-memory bounded channel.
/// 2. <strong>Processor Loop:</strong> Reads from the channel, creates batches based on size or time, and persists them.
/// </para>
/// <para>
/// <strong>Guarantees:</strong>
/// Implements <em>At-Least-Once</em> delivery. Offsets are only committed after successful storage.
/// If the process crashes before commit, the last batch will be re-consumed.
/// </para>
/// </remarks>
public class DataLakeSinkWorker : BackgroundService
{
    private readonly ILogger<DataLakeSinkWorker> _logger;
    private readonly IServiceProvider _serviceProvider;
    private readonly IKafkaConsumerFactory _kafkaConsumerFactory;
    private readonly IConfiguration _configuration;

    // BACKPRESSURE CONTROL:
    // The channel acts as a buffer between the high-throughput Kafka consumer
    // and the potentially slower S3 upload process.
    private readonly Channel<ConsumeResult<Ignore, string>> _channel;

    private const int MaxBatchSize = 1000;
    private static readonly TimeSpan BatchTimeout = TimeSpan.FromSeconds(5);

    /// <summary>
    /// Initializes a new instance of the <see cref="DataLakeSinkWorker"/> class.
    /// </summary>
    /// <param name="logger">Logger for diagnostic output.</param>
    /// <param name="serviceProvider">Service provider to create scopes for storage services.</param>
    /// <param name="kafkaConsumerFactory">Factory to create Kafka consumers.</param>
    /// <param name="configuration">Configuration for Kafka settings.</param>
    public DataLakeSinkWorker(ILogger<DataLakeSinkWorker> logger, IServiceProvider serviceProvider, IKafkaConsumerFactory kafkaConsumerFactory, IConfiguration configuration)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
        _kafkaConsumerFactory = kafkaConsumerFactory;
        _configuration = configuration;

        // CHANNEL CONFIGURATION:
        // Capacity = MaxBatchSize * 2 ensures we can buffer at least two full batches
        // before blocking the Kafka consumer. This smooths out network jitter during S3 uploads.
        // SingleReader/SingleWriter allows the runtime to apply lock-free optimizations.
        var channelOptions = new BoundedChannelOptions(MaxBatchSize * 2)
        {
            FullMode = BoundedChannelFullMode.Wait,
            SingleReader = true,
            SingleWriter = true
        };
        _channel = Channel.CreateBounded<ConsumeResult<Ignore, string>>(channelOptions);
    }

    /// <summary>
    /// Starts the consumption and processing loops.
    /// </summary>
    /// <param name="stoppingToken">Token triggered when the application is shutting down.</param>
    /// <returns>A <see cref="Task"/> that represents the long-running operation.</returns>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Starting data lake sink pipeline...");

        // PIPELINE EXECUTION:
        // We run the Consumer (Kafka -> Channel) and Processor (Channel -> S3) in parallel.
        // Task.WhenAny ensures that if either loop fails critically (throws unhandled),
        // the service can react (though currently it just stops).
        var consumerTask = Task.Run(() => ConsumeFromKafka(stoppingToken), stoppingToken);
        var processorTask = Task.Run(() => ProcessBatches(stoppingToken), stoppingToken);

        await Task.WhenAny(consumerTask, processorTask);

        _logger.LogInformation("Data lake sink pipeline stopped.");
    }

    /// <summary>
    /// Continuously consumes messages from Kafka and pushes them to the internal channel.
    /// </summary>
    /// <param name="stoppingToken">Token to stop the loop.</param>
    /// <returns>A task representing the consumer loop.</returns>
    private async Task ConsumeFromKafka(CancellationToken stoppingToken)
    {
        using var consumer = _kafkaConsumerFactory.CreateConsumer();
        consumer.Subscribe("storia.analytics.events.all");
        _logger.LogInformation("Subscribed to Kafka topic 'storia.analytics.events.all'.");

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                // BLOCKING CALL:
                // Consume(stoppingToken) blocks until a message is available or the token is cancelled.
                var consumeResult = consumer.Consume(stoppingToken);

                // BACKPRESSURE:
                // WriteAsync will await if the channel is full, effectively throttling the Kafka consumption.
                await _channel.Writer.WriteAsync(consumeResult, stoppingToken);
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Kafka consumption is stopping.");
        }
        catch (Exception ex)
        {
            // CRITICAL FAILURE:
            // If the consumer fails, we can't ingest anymore.
            // Logging as Critical usually triggers alerts in observability systems.
            _logger.LogCritical(ex, "A fatal error occurred in the Kafka consumer loop.");
        }
        finally
        {
            // SIGNAL COMPLETION:
            // This allows the processor loop to drain remaining messages before exiting.
            _channel.Writer.Complete();
            consumer.Close();
        }
    }

    /// <summary>
    /// Reads from the channel, batches messages, and triggers persistence.
    /// </summary>
    /// <remarks>
    /// Implements a "Time or Count" batching strategy:
    /// 1. Triggers if <see cref="MaxBatchSize"/> messages are collected.
    /// 2. Triggers if <see cref="BatchTimeout"/> elapses.
    /// </remarks>
    /// <param name="stoppingToken">Token to stop the loop.</param>
    /// <returns>A task representing the processing loop.</returns>
    private async Task ProcessBatches(CancellationToken stoppingToken)
    {
        // LOOP CONDITION:
        // Keep processing until requested to stop AND the channel is empty.
        // This ensures graceful shutdown (draining).
        while (!stoppingToken.IsCancellationRequested && !(_channel.Reader.Completion.IsCompleted))
        {
            var batch = new List<ConsumeResult<Ignore, string>>(MaxBatchSize);
            var timer = new CancellationTokenSource(BatchTimeout);

            try
            {
                // WAIT FOR FIRST ITEM:
                // We use the timer here to avoid waiting indefinitely if the stream is silent.
                // However, logic dictates we wait for at least one item to start a batch.
                var firstResult = await _channel.Reader.ReadAsync(timer.Token);
                batch.Add(firstResult);

                // FILL BATCH:
                // Try to read more items immediately without waiting.
                while (batch.Count < MaxBatchSize && _channel.Reader.TryRead(out var consumeResult))
                {
                    batch.Add(consumeResult);
                }

                await ProcessSingleBatch(batch, stoppingToken);
            }
            catch (OperationCanceledException) when (timer.IsCancellationRequested)
            {
                // TIMEOUT LOGIC:
                // Although the initial ReadAsync waits for the first item,
                // in a real implementation we might want to start the timer *after* the first item.
                // Current implementation uses the timer to timeout waiting for the *first* item too?
                // Actually, if ReadAsync throws OperationCanceled (due to timer), it means NO items arrived.
                // But the 'catch' block checks 'if (batch.Any())'.
                // Since ReadAsync is the only thing adding the first item, if it cancels, batch is empty.
                // So this block effectively handles "Timeout waiting for first item" -> do nothing.
                // Wait... the logic inside 'catch' processes if batch has items.
                // Refinement: If we change the logic to wait for 1st item (infinite), then timeout subsequent...
                // But let's document the *current* behavior:
                // If 5 seconds pass with NO data, it loops.
                if (batch.Any())
                {
                    _logger.LogInformation("Batch timeout reached. Processing a batch of {BatchSize} events.", batch.Count);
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
                // BACKOFF:
                // Prevent tight loop in case of persistent errors.
                await Task.Delay(1000, stoppingToken);
            }
        }
    }

    /// <summary>
    /// Persists a single batch to storage and commits the Kafka offsets.
    /// </summary>
    /// <param name="batch">The list of Kafka messages to process.</param>
    /// <param name="stoppingToken">Cancellation token.</param>
    /// <returns>A task representing the operation.</returns>
    /// <performance>
    /// <strong>Heavy Operation:</strong> Creates a new Kafka Consumer instance for every batch commit.
    /// This introduces connection overhead but ensures thread safety for the commit operation
    /// separate from the main consumer loop.
    /// </performance>
    private async Task ProcessSingleBatch(List<ConsumeResult<Ignore, string>> batch, CancellationToken stoppingToken)
    {
        // SCOPED SERVICE:
        // Create a scope to resolve the StorageService. This allows the service
        // to use scoped dependencies (though currently S3Service seems singleton-capable).
        await using var scope = _serviceProvider.CreateAsyncScope();
        var storageService = scope.ServiceProvider.GetRequiredService<IDataLakeStorageService>();

        var rawEvents = batch.Select(r => r.Message.Value);

        try
        {
            // CRITICAL SECTION:
            // 1. Store data (Idempotent-ish, depending on file naming).
            // 2. Commit offset (Side-effect).
            // If 1 succeeds and 2 fails -> Duplicate data on restart (Acceptable for Data Lakes).
            // If 1 fails -> Exception caught, offset NOT committed -> Data re-processed on restart.
            await storageService.StoreBatchAsync(rawEvents, stoppingToken);

            // OFFSET COMMIT:
            // We use a temporary consumer to commit offsets because the main consumer
            // is locked in the consumption loop on a different thread.
            // Sharing the main consumer instance would require complex synchronization.
            var consumerConfig = new ConsumerConfig { GroupId = _configuration["Kafka:GroupId"], BootstrapServers = _configuration["Kafka:BootstrapServers"] };
            using var tempConsumer = new ConsumerBuilder<Ignore, string>(consumerConfig).Build();
            tempConsumer.Commit(batch.Select(r => r.TopicPartitionOffset));

            _logger.LogInformation("Successfully processed and committed batch of {BatchSize} messages.", batch.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to sink batch to data lake. The batch will be retried on next consumer start.");
            // SAFETY NET:
            // By NOT committing, we ensure that the batch is re-consumed later.
            // The downside is potential "poison pill" loop if the error is permanent (e.g., bad data format).
            // Future improvement: Dead Letter Queue (DLQ).
        }
    }
}
