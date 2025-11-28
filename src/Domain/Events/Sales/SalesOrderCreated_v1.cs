using System;
using System.Collections.Generic;
using StorIA.Core.Domain.Attributes;
using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Domain.Events.Sales
{
    /// <summary>
    /// Event raised when a sales order is created (Version 1).
    /// </summary>
    /// <param name="AggregateId">The unique identifier of the sales order.</param>
    /// <param name="TenantId">The tenant identifier.</param>
    /// <param name="CustomerId">The customer identifier.</param>
    /// <param name="QuoteId">The originating quote identifier.</param>
    /// <param name="OrderDate">The date the order was placed.</param>
    /// <param name="ShippingAddress">The shipping address.</param>
    /// <param name="BillingAddress">The billing address.</param>
    /// <param name="LineItems">The items ordered.</param>
    [EventVersion(1)]
    public record SalesOrderCreated_v1(
        Guid AggregateId,
        Guid TenantId,
        Guid CustomerId,
        Guid QuoteId,
        DateTime OrderDate,
        Address ShippingAddress,
        Address BillingAddress,
        List<SalesOrderLineItem> LineItems
    ) : DomainEventBase(AggregateId);
}
