using System;

namespace StorIA.Core.Domain.Events.Financials
{
    /// <summary>
    /// Event raised when a payment is registered for an invoice.
    /// </summary>
    /// <param name="AggregateId">The unique identifier of the invoice.</param>
    /// <param name="TenantId">The tenant identifier.</param>
    /// <param name="PaymentDate">The date the payment was received.</param>
    /// <param name="AmountPaid">The amount paid.</param>
    /// <param name="UserId">The identifier of the user who recorded the payment.</param>
    public record InvoicePaidEvent(
        Guid AggregateId,
        Guid TenantId,
        DateTime PaymentDate,
        decimal AmountPaid,
        Guid UserId
    ) : DomainEventBase(AggregateId);
}
