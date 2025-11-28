using System;
using MediatR;

namespace StorIA.Core.Domain.Events.Sales;

/// <summary>
/// Event raised when a sales order is approved and is ready for fulfillment.
/// </summary>
/// <remarks>
/// Implements <see cref="INotification"/> for MediatR dispatching.
/// </remarks>
/// <param name="AggregateId">The unique identifier of the sales order.</param>
public record SalesOrderApproved(Guid AggregateId) : IDomainEvent, INotification
{
    /// <summary>
    /// The unique identifier for this event instance.
    /// </summary>
    public Guid EventId { get; init; } = Guid.NewGuid();

    /// <summary>
    /// The timestamp when the event occurred.
    /// </summary>
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;

    /// <summary>
    /// The version of this event schema.
    /// </summary>
    public int Version { get; init; } = 1;
}
