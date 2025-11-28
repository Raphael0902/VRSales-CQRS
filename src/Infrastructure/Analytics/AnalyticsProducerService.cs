using Confluent.Kafka;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace StorIA.Infrastructure.Analytics;

/// <summary>
/// A low-level service for producing raw string messages to Kafka.
/// Used by components that need fine-grained control over the message format or for testing purposes.
/// </summary>
public class AnalyticsProducerService : IAnalyticsProducerService
{
    private readonly IProducer<Null, string> _producer;
    private readonly ILogger<AnalyticsProducerService> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="AnalyticsProducerService"/>.
    /// </summary>
    public AnalyticsProducerService(IConfiguration configuration, ILogger<AnalyticsProducerService> logger)
    {
        _logger = logger;
        var producerConfig = new ProducerConfig
        {
            BootstrapServers = configuration["Kafka:BootstrapServers"],
        };

        _producer = new ProducerBuilder<Null, string>(producerConfig).Build();
        _logger.LogInformation("Kafka Analytics Producer initialized for Bootstrap Servers: {BootstrapServers}", configuration["Kafka:BootstrapServers"]);
    }

    /// <inheritdoc/>
    public async Task ProduceAsync(string topic, string message, CancellationToken cancellationToken)
    {
        try
        {
            // Await delivery result (different from fire-and-forget pattern in EventBus).
            var deliveryResult = await _producer.ProduceAsync(topic, new Message<Null, string> { Value = message }, cancellationToken);
            _logger.LogDebug("Message delivered to {Topic} partition {Partition} at offset {Offset}", topic, deliveryResult.Partition, deliveryResult.Offset);
        }
        catch (ProduceException<Null, string> e)
        {
            _logger.LogError(e, "Failed to deliver message to Kafka topic {Topic}: {Reason}", topic, e.Error.Reason);
            throw;
        }
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        _producer.Flush(TimeSpan.FromSeconds(10));
        _producer.Dispose();
        _logger.LogInformation("Kafka Analytics Producer disposed.");
    }
}
