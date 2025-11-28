using System;
using System.Text.Json;
using System.Threading.Tasks;

using Confluent.Kafka;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

using StorIA.Core.Application.Interfaces;

namespace StorIA.Infrastructure.Analytics;

/// <summary>
/// Implements the <see cref="IAnalyticsEventBus"/> using Apache Kafka as the underlying transport.
/// </summary>
/// <remarks>
/// <para>
/// <b>Architecture:</b>
/// Designed as a high-throughput, fire-and-forget producer. It streams domain events to the Analytics/Data Lake plane.
/// </para>
/// <para>
/// <b>Resilience:</b>
/// Uses an internal in-memory buffer (librdkafka) to handle temporary network glitches.
/// However, it prioritizes availability and latency over strict durability (Acks.Leader).
/// </para>
/// </remarks>
public sealed class KafkaAnalyticsEventBus : IAnalyticsEventBus, IDisposable
{
    private readonly IProducer<Null, string> _producer;
    private readonly ILogger<KafkaAnalyticsEventBus> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="KafkaAnalyticsEventBus"/>.
    /// </summary>
    /// <param name="configuration">Contains Kafka connection settings.</param>
    /// <param name="logger">Logger.</param>
    public KafkaAnalyticsEventBus(IConfiguration configuration, ILogger<KafkaAnalyticsEventBus> logger)
    {
        _logger = logger;
        var producerConfig = new ProducerConfig
        {
            BootstrapServers = configuration["Kafka:BootstrapServers"],
            // Optimization for throughput:
            // Wait up to 5ms to batch messages together.
            LingerMs = 5,
            // Use Snappy compression for good balance of CPU/bandwidth.
            CompressionType = CompressionType.Snappy,
            // Only wait for leader acknowledgement.
            Acks = Acks.Leader
        };

        _producer = new ProducerBuilder<Null, string>(producerConfig).Build();
        _logger.LogInformation("Kafka Analytics Event Bus initialized for Bootstrap Servers: {BootstrapServers}", producerConfig.BootstrapServers);
    }

    /// <summary>
    /// Publishes a message to the specified analytics topic.
    /// </summary>
    /// <typeparam name="T">The message type.</typeparam>
    /// <param name="topic">The target Kafka topic.</param>
    /// <param name="message">The payload.</param>
    /// <returns>A completed task (fire-and-forget).</returns>
    public Task PublishAsync<T>(string topic, T message) where T : class
    {
        try
        {
            var messageJson = JsonSerializer.Serialize(message);

            // Non-blocking enqueue to local buffer.
            _producer.Produce(topic, new Message<Null, string> { Value = messageJson }, (deliveryReport) =>
            {
                if (deliveryReport.Error.Code != ErrorCode.NoError)
                {
                    _logger.LogError("Failed to deliver analytics event to Kafka topic {Topic}. Reason: {Reason}", topic, deliveryReport.Error.Reason);
                }
            });

            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            // Catch serialization errors or immediate buffer full errors.
            _logger.LogError(ex, "An error occurred while publishing an event to Kafka topic {Topic}.", topic);
            return Task.CompletedTask;
        }
    }

    /// <summary>
    /// Flushes pending messages and closes the producer connection.
    /// </summary>
    public void Dispose()
    {
        // Block up to 10s to send remaining messages during shutdown.
        _producer.Flush(TimeSpan.FromSeconds(10));
        _producer.Dispose();
        _logger.LogInformation("Kafka Analytics Event Bus disposed.");
    }
}
