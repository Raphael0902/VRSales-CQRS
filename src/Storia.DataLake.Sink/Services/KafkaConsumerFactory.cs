using Confluent.Kafka;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

using StorIA.DataLake.Sink.Abstractions;

namespace StorIA.DataLake.Sink.Services;

/// <summary>
/// Provides a factory mechanism to instantiate Kafka Consumers with standardized configuration.
/// </summary>
public class KafkaConsumerFactory : IKafkaConsumerFactory
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<DataLakeSinkWorker> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="KafkaConsumerFactory"/> class.
    /// </summary>
    /// <param name="configuration">The application configuration root.</param>
    /// <param name="logger">The logger instance.</param>
    public KafkaConsumerFactory(IConfiguration configuration, ILogger<DataLakeSinkWorker> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    /// <summary>
    /// Creates a configured <see cref="IConsumer{Ignore, string}"/> ready for subscription.
    /// </summary>
    /// <remarks>
    /// Reads settings from "Kafka:BootstrapServers" and "Kafka:GroupId".
    /// Defaults GroupId to "storia-datalake-sink-group" if not specified.
    /// </remarks>
    /// <returns>
    /// A new consumer instance.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown if configuration is missing required keys.</exception>
    public IConsumer<Ignore, string> CreateConsumer()
    {
        // RELIABILITY CONFIGURATION:
        // EnableAutoCommit = false ensures we only commit offsets after successful storage in the Data Lake.
        // AutoOffsetReset = Earliest ensures we don't miss messages if the group is new or offsets are lost.
        var consumerConfig = new ConsumerConfig
        {
            BootstrapServers = _configuration["Kafka:BootstrapServers"],
            GroupId = _configuration["Kafka:GroupId"] ?? "storia-datalake-sink-group",
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false,
            StatisticsIntervalMs = 30000
        };

        return new ConsumerBuilder<Ignore, string>(consumerConfig)
            // MONITORING:
            // Logs internal librdkafka statistics to Debug level for troubleshooting throughput/lag issues.
            .SetStatisticsHandler((_, json) => _logger.LogDebug($"Kafka Consumer Stats: {json}"))
            .Build();
    }
}
