using System;

namespace Storia.Analytics.Processor.Models;

/// <summary>
/// Represents a persistent DTO for the raw event log table (`raw_events`).
/// This structure acts as the immutable source of truth for all ingested events in the Data Lake.
/// </summary>
/// <remarks>
/// This model is designed for high-throughput batch inserts.
/// It deliberately stores the payload as a string to avoid schema-on-write constraints.
/// </remarks>
public class RawEventDto
{
    /// <summary>
    /// Gets the unique identifier of the domain event.
    /// This ID allows for idempotency checks and deduplication.
    /// </summary>
    /// <value>A standard GUID.</value>
    public Guid EventId { get; init; }

    /// <summary>
    /// Gets the type name of the event (e.g., "OrderCreated").
    /// Used for partitioning and filtering the raw stream.
    /// </summary>
    /// <value>A non-null, non-empty string.</value>
    public string EventType { get; init; } = string.Empty;

    /// <summary>
    /// Gets the UTC timestamp when the event originally occurred in the domain.
    /// This is the business time, distinct from ingestion time.
    /// </summary>
    /// <value>UTC DateTime.</value>
    public DateTime OccurredOn { get; init; }

    /// <summary>
    /// Gets the serialized JSON payload of the event.
    /// Stored as a raw string to preserve the exact structure at the time of ingestion.
    /// </summary>
    /// <value>A valid JSON string.</value>
    public string RawEventPayload { get; init; } = string.Empty;
}
