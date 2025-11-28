using Confluent.Kafka;

namespace StorIA.DataLake.Sink.Abstractions;

/// <summary>
/// Defines a factory for creating configured Kafka consumer instances.
/// </summary>
/// <remarks>
/// This abstraction isolates the configuration and instantiation logic of the Kafka consumer,
/// facilitating testing and dynamic configuration reloading.
/// </remarks>
public interface IKafkaConsumerFactory
{
    /// <summary>
    /// Creates and configures a new Kafka consumer instance.
    /// </summary>
    /// <remarks>
    /// The returned consumer is not subscribed to any topics by default.
    /// The caller is responsible for the lifecycle (Dispose) of the returned consumer.
    /// </remarks>
    /// <returns>
    /// A generic <see cref="IConsumer{TKey, TValue}"/> configured with <see cref="Ignore"/> keys and <see cref="string"/> values.
    /// </returns>
    /// <exception cref="System.InvalidOperationException">
    /// Thrown if the Kafka configuration is invalid or missing.
    /// </exception>
    /// <threadsafety>
    /// This method is thread-safe and can be called concurrently to create independent consumers.
    /// </threadsafety>
    IConsumer<Ignore, string> CreateConsumer();
}
