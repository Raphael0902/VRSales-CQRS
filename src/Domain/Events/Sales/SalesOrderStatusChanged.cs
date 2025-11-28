using System;
using StorIA.Core.Domain.Enums;

namespace StorIA.Core.Domain.Events.Sales
{
    /// <summary>
    /// Event raised when the status of a sales order changes.
    /// </summary>
    /// <param name="AggregateId">The unique identifier of the sales order.</param>
    /// <param name="NewStatus">The new status of the order.</param>
    public record SalesOrderStatusChanged(
        Guid AggregateId,
        SalesOrderStatus NewStatus
    ) : DomainEventBase(AggregateId);
}
