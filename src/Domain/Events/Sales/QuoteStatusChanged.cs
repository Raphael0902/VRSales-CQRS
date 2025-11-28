using System;
using StorIA.Core.Domain.Enums;

namespace StorIA.Core.Domain.Events.Sales
{
    /// <summary>
    /// Event raised when the status of a sales quote changes.
    /// </summary>
    /// <param name="AggregateId">The unique identifier of the quote.</param>
    /// <param name="NewStatus">The new status of the quote.</param>
    public record QuoteStatusChanged(
        Guid AggregateId,
        QuoteStatus NewStatus
    ) : DomainEventBase(AggregateId);
}
