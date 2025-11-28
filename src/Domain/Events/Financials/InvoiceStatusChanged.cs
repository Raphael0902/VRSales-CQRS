using System;

using StorIA.Core.Domain.Enums;

namespace StorIA.Core.Domain.Events.Financials
{
    /// <summary>
    /// Event raised when the status of an invoice changes (e.g., from Draft to Issued).
    /// </summary>
    /// <param name="AggregateId">The unique identifier of the invoice.</param>
    /// <param name="NewStatus">The new status of the invoice.</param>
    public record InvoiceStatusChanged(
        Guid AggregateId,
        InvoiceStatus NewStatus
    ) : DomainEventBase(AggregateId);
}
