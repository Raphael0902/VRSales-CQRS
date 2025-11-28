using System;

namespace StorIA.Core.Domain.Events.Sales;

/// <summary>
/// Event raised when an order requires manual intervention or review.
/// </summary>
/// <remarks>
/// This typically happens when an order fails automated validation rules (e.g., high risk, credit limit exceeded).
/// </remarks>
/// <param name="OrderId">The unique identifier of the flagged order.</param>
public record OrderFlaggedForManualReviewEvent(Guid OrderId) : IDomainEvent
{
    /// <summary>
    /// Gets the unique identifier of the event.
    /// </summary>
    public Guid EventId { get; } = Guid.NewGuid();

    /// <summary>
    /// Gets the unique identifier of the aggregate root (Order).
    /// </summary>
    public Guid AggregateId => OrderId;

    /// <summary>
    /// Gets the UTC timestamp when the event occurred.
    /// </summary>
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
