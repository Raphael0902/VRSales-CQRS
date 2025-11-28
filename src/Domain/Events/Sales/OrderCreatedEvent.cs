using System;
using StorIA.Core.Domain.Events;

namespace StorIA.Core.Domain.Events.Sales
{
    /// <summary>
    /// Event raised when a generic order is created.
    /// </summary>
    /// <remarks>
    /// This may be a legacy event or a simplified view of order creation.
    /// Consider using <see cref="SalesOrderCreated_v2"/> for full fidelity.
    /// </remarks>
    /// <param name="OrderId">The unique identifier of the order.</param>
    /// <param name="CustomerId">The identifier of the customer.</param>
    /// <param name="OrderTotal">The total amount of the order.</param>
    /// <param name="CustomerTier">The tier of the customer (e.g., "Gold", "Silver").</param>
    public record OrderCreatedEvent(
        Guid OrderId,
        Guid CustomerId,
        decimal OrderTotal,
        string CustomerTier
    ) : DomainEventBase(OrderId);
}
