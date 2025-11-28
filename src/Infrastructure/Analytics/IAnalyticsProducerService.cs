using System;
using System.Threading;
using System.Threading.Tasks;

namespace StorIA.Infrastructure.Analytics;

/// <summary>
/// Defines the contract for a service capable of publishing raw messages to an analytics ingestion pipeline (e.g., Kafka).
/// </summary>
public interface IAnalyticsProducerService : IDisposable
{
    /// <summary>
    /// Asynchronously produces a message payload to a specified topic.
    /// </summary>
    /// <param name="topic">The target topic name.</param>
    /// <param name="message">The raw message string (e.g., JSON).</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task ProduceAsync(string topic, string message, CancellationToken cancellationToken);
}
