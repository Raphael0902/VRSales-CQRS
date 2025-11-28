using System.Threading.Tasks;

namespace Storia.Analytics.Processor.Abstractions;

/// <summary>
/// Defines the contract for a resilience service responsible for handling messages that have permanently failed processing.
/// Implements the Dead-Letter Queue (DLQ) pattern to ensure data consistency and auditability without blocking the main pipeline.
/// </summary>
/// <remarks>
/// This service acts as a safety net. Messages sent here have exhausted all retry policies defined in the consumer.
/// Implementations must guarantee durability of the failed message to prevent data loss.
/// </remarks>
/// <threadsafety>
/// Implementations must be thread-safe and capable of handling concurrent calls from multiple consumer threads.
/// </threadsafety>
public interface IDlqService
{
    /// <summary>
    /// Asynchronously publishes a failed message and its metadata to a dedicated Dead-Letter Queue storage.
    /// </summary>
    /// <param name="failedMessage">
    /// The raw content of the message that could not be processed.
    /// Pre-condition: Must not be null or empty.
    /// </param>
    /// <param name="exception">
    /// The final exception caught during the processing attempt.
    /// Used for diagnostics and root cause analysis.
    /// Pre-condition: Must not be null.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> representing the asynchronous operation.
    /// The task completes only when the message is successfully persisted to the DLQ.
    /// </returns>
    /// <exception cref="System.ArgumentNullException">
    /// Thrown when <paramref name="failedMessage"/> or <paramref name="exception"/> is null.
    /// </exception>
    /// <exception cref="System.Exception">
    /// Implementations may propagate infrastructure exceptions (e.g., Kafka availability issues)
    /// if the DLQ itself is unreachable, potentially triggering a circuit breaker.
    /// </exception>
    Task PublishAsync(string failedMessage, System.Exception exception);
}
