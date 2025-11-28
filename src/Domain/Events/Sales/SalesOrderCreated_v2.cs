using System;
using System.Collections.Generic;
using StorIA.Core.Domain.Attributes;
using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Domain.Events.Sales
{
    /// <summary>
    /// Event raised when a sales order is created (Version 2).
    /// </summary>
    /// <remarks>
    /// Includes support for discount codes.
    /// </remarks>
    /// <param name="AggregateId">The unique identifier of the sales order.</param>
    /// <param name="TenantId">The tenant identifier.</param>
    /// <param name="CustomerId">The customer identifier.</param>
    /// <param name="QuoteId">The originating quote identifier.</param>
    /// <param name="OrderDate">The date the order was placed.</param>
    /// <param name="ShippingAddress">The shipping address.</param>
    /// <param name="BillingAddress">The billing address.</param>
    /// <param name="LineItems">The items ordered.</param>
    /// <param name="DiscountCode">The discount code applied to the order.</param>
    [EventVersion(2)]
    public record SalesOrderCreated_v2(
        Guid AggregateId,
        Guid TenantId,
        Guid CustomerId,
        Guid QuoteId,
        DateTime OrderDate,
        Address ShippingAddress,
        Address BillingAddress,
        List<SalesOrderLineItem> LineItems,
        string DiscountCode
    ) : DomainEventBase(AggregateId);
}
