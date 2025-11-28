using System;
using System.Text.Json;
using System.Threading.Tasks;

using Confluent.Kafka;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

using Storia.Analytics.Processor.Abstractions;

namespace Storia.Analytics.Processor.Services;

/// <summary>
/// Implements the <see cref="IDlqService"/> using a dedicated Kafka producer.
/// Publishes failed messages to a standard Dead-Letter Queue (DLQ) topic for later inspection and replay.
/// </summary>
/// <remarks>
/// This service encapsulates the Kafka producer lifecycle.
/// It is configured with `Acks.All` to ensure maximum durability for error records.
/// </remarks>
public class KafkaDlqService : IDlqService, IDisposable
{
    private const string DlqTopic = "storia.analytics.events.dlq";
    private readonly IProducer<Null, string> _producer;
    private readonly ILogger<KafkaDlqService> _logger;

    /// <summary>
    /// Gets the underlying Kafka producer instance.
    /// Exposed for testing or extensibility purposes.
    /// </summary>
    protected virtual IProducer<Null, string> Producer => _producer;

    /// <summary>
    /// Initializes a new instance of the <see cref="KafkaDlqService"/> class.
    /// </summary>
    /// <param name="configuration">Configuration for Kafka bootstrap servers.</param>
    /// <param name="logger">Logger for diagnostics.</param>
    public KafkaDlqService(IConfiguration configuration, ILogger<KafkaDlqService> logger)
    {
        _logger = logger;

        // Internal rationale: Explicitly creating a producer separate from the main consumer
        // to avoid shared state issues and to allow different configuration (e.g., Acks).
        var producerConfig = new ProducerConfig
        {
            BootstrapServers = configuration["Kafka:BootstrapServers"],
            // Reliability is more important for the DLQ than raw throughput.
            Acks = Acks.All
        };

        _producer = new ProducerBuilder<Null, string>(producerConfig).Build();
    }

    /// <inheritdoc/>
    /// <remarks>
    /// Wraps the original message in a JSON envelope containing error metadata (timestamp, exception details).
    /// </remarks>
    public async Task PublishAsync(string failedMessage, Exception exception)
    {
        try
        {
            // Create a structured error envelope
            var dlqMessage = new
            {
                OriginalMessage = failedMessage,
                ErrorTimestamp = DateTime.UtcNow,
                ErrorMessage = exception.Message,
                ErrorDetails = exception.ToString(),
                ProcessorService = "Storia.Analytics.Processor"
            };

            var messageJson = JsonSerializer.Serialize(dlqMessage);

            await Producer.ProduceAsync(DlqTopic, new Message<Null, string> { Value = messageJson });
            _logger.LogInformation("Successfully published failed message to DLQ topic: {DlqTopic}", DlqTopic);
        }
        catch (Exception ex)
        {
            // CRITICAL: If we can't write to the DLQ, we have a double fault.
            // Logging as Critical alerts operations teams immediately.
            _logger.LogCritical(ex, "Failed to publish message to the DLQ. This may result in data loss.");
        }
    }

    /// <summary>
    /// Flushes any pending messages and closes the Kafka producer handle.
    /// </summary>
    public void Dispose()
    {
        Producer.Flush(TimeSpan.FromSeconds(5));
        Producer.Dispose();
        GC.SuppressFinalize(this);
    }
}
