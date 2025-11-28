namespace StorIA.Core.Domain.Entities;

/// <summary>
/// Tracks the processing of incoming integration events to ensure idempotency.
/// </summary>
public class ProcessedEvent
{
    /// <summary>
    /// The unique identifier of the event that has been processed.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// The UTC timestamp when processing was completed.
    /// </summary>
    public DateTime ProcessedOnUtc { get; set; }
}
