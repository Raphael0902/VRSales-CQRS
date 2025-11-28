using System;
using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Domain.Events.Sales
{
    /// <summary>
    /// Event raised when a new customer is created.
    /// </summary>
    /// <param name="AggregateId">The unique identifier of the customer.</param>
    /// <param name="TenantId">The tenant identifier.</param>
    /// <param name="Name">The name of the customer or company.</param>
    /// <param name="TaxId">The tax identification number (e.g., SSN, EIN).</param>
    /// <param name="BillingAddress">The billing address details.</param>
    /// <param name="ShippingAddress">The shipping address details.</param>
    /// <param name="IsActive">Indicates if the customer is active.</param>
    public record CustomerCreated(
        Guid AggregateId,
        Guid TenantId,
        string Name,
        string TaxId,
        Address BillingAddress,
        Address ShippingAddress,
        bool IsActive
    ) : DomainEventBase(AggregateId);
}
