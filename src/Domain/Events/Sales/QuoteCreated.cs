using System;
using System.Collections.Generic;
using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Domain.Events.Sales
{
    /// <summary>
    /// Event raised when a sales quote is created.
    /// </summary>
    /// <param name="AggregateId">The unique identifier of the quote.</param>
    /// <param name="TenantId">The tenant identifier.</param>
    /// <param name="CustomerId">The customer identifier.</param>
    /// <param name="IssueDate">The date the quote was issued.</param>
    /// <param name="ValidUntil">The expiration date of the quote.</param>
    /// <param name="LineItems">The list of items quoted.</param>
    public record QuoteCreated(
        Guid AggregateId,
        Guid TenantId,
        Guid CustomerId,
        DateTime IssueDate,
        DateTime ValidUntil,
        List<QuoteLineItem> LineItems
    ) : DomainEventBase(AggregateId);
}
