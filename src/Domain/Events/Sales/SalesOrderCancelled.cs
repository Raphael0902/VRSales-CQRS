using System;

namespace StorIA.Core.Domain.Events.Sales
{
    /// <summary>
    /// Event raised when a sales order is cancelled.
    /// </summary>
    /// <param name="AggregateId">The unique identifier of the sales order.</param>
    /// <param name="UserId">The identifier of the user who cancelled the order.</param>
    /// <param name="Reason">The reason for cancellation.</param>
    public record SalesOrderCancelled(
        Guid AggregateId,
        Guid UserId,
        string Reason
    ) : DomainEventBase(AggregateId);
}
