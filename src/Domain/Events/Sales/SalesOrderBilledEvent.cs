using System;
using System.Collections.Generic;

namespace StorIA.Core.Domain.Events.Sales
{
    /// <summary>
    /// Event raised when a sales order has been billed (invoiced).
    /// </summary>
    /// <param name="AggregateId">The unique identifier of the Sales Order.</param>
    /// <param name="TenantId">The tenant identifier.</param>
    /// <param name="CustomerId">The customer identifier.</param>
    /// <param name="UserId">The identifier of the user who triggered the billing.</param>
    /// <param name="TotalAmount">The total billed amount.</param>
    /// <param name="LineItems">The list of line items included in this billing.</param>
    /// <param name="RequestId">An idempotency key for the request.</param>
    public record SalesOrderBilledEvent(
        Guid AggregateId,
        Guid TenantId,
        Guid CustomerId,
        Guid UserId,
        decimal TotalAmount,
        List<SalesOrderBilledEvent.BilledLineItem> LineItems,
        Guid RequestId
    ) : DomainEventBase(AggregateId)
    {
        /// <summary>
        /// Represents a line item in the billing event.
        /// </summary>
        /// <param name="ItemId">The product item ID.</param>
        /// <param name="Description">Item description.</param>
        /// <param name="Quantity">Quantity billed.</param>
        /// <param name="UnitPrice">Unit price at billing time.</param>
        public record BilledLineItem(
            Guid ItemId,
            string Description,
            int Quantity,
            decimal UnitPrice
        );
    }
}
