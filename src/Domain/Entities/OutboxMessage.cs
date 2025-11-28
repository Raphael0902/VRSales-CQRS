namespace StorIA.Core.Domain.Entities;

/// <summary>
/// Represents a message waiting to be dispatched to a message broker.
/// </summary>
/// <remarks>
/// Implements the Transactional Outbox pattern to ensure atomicity between database updates and message publishing.
/// </remarks>
public class OutboxMessage
{
    /// <summary>
    /// Unique message identifier.
    /// </summary>
    public Guid Id { get; private set; } = Guid.NewGuid();

    /// <summary>
    /// The type of event being published (e.g., "OrderCreated").
    /// </summary>
    public string EventType { get; private set; }

    /// <summary>
    /// Serialized payload of the message.
    /// </summary>
    public string Content { get; private set; }

    /// <summary>
    /// Timestamp when the event occurred.
    /// </summary>
    public DateTime OccurredOnUtc { get; private set; }

    /// <summary>
    /// Timestamp when the message was successfully processed/published.
    /// </summary>
    public DateTime? ProcessedOnUtc { get; private set; }

    /// <summary>
    /// Error message if processing failed.
    /// </summary>
    public string? Error { get; private set; }

#pragma warning disable CS8618
    private OutboxMessage() { }
#pragma warning restore CS8618

    /// <summary>
    /// Creates a new outbox message.
    /// </summary>
    public OutboxMessage(string eventType, string content, DateTime occurredOnUtc)
    {
        EventType = eventType;
        Content = content;
        OccurredOnUtc = occurredOnUtc;
    }

    /// <summary>
    /// Marks the message as successfully processed.
    /// </summary>
    public void MarkAsProcessed(DateTime processedOnUtc)
    {
        ProcessedOnUtc = processedOnUtc;
    }

    /// <summary>
    /// Marks the message as failed.
    /// </summary>
    public void MarkAsFailed(string error)
    {
        Error = error;
    }
}
