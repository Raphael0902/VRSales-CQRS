using System.Threading.Tasks;

namespace StorIA.Core.Application.Interfaces;

/// <summary>
/// Defines the contract for a high-throughput event bus dedicated to the analytics plane.
/// This bus is optimized for streaming large volumes of data and is intentionally kept
/// separate from the transactional IMessageBroker.
/// </summary>
public interface IAnalyticsEventBus
{
    /// <summary>
    /// Publishes an event to a specific analytics topic in a "fire-and-forget" manner.
    /// The implementation should handle batching and compression for high performance
    /// and should not block the caller.
    /// </summary>
    /// <typeparam name="T">The type of the event payload.</typeparam>
    /// <param name="topic">The destination topic for the event.</param>
    /// <param name="message">The event message to publish.</param>
    /// <returns>A task that completes when the message has been handed off to the producer buffer.</returns>
    Task PublishAsync<T>(string topic, T message) where T : class;
}
