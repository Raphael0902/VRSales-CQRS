using System;
using System.Collections.Generic;

using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Domain.Events.Financials
{
    /// <summary>
    /// Event raised when a customer invoice is created.
    /// </summary>
    /// <param name="AggregateId">The unique identifier of the invoice.</param>
    /// <param name="TenantId">The tenant identifier.</param>
    /// <param name="SalesOrderId">The identifier of the originating sales order.</param>
    /// <param name="CustomerId">The identifier of the customer.</param>
    /// <param name="IssueDate">The date the invoice was issued.</param>
    /// <param name="DueDate">The date payment is due.</param>
    /// <param name="TotalAmount">The total amount of the invoice.</param>
    /// <param name="LineItems">The list of line items included in the invoice.</param>
    public record InvoiceCreated(
        Guid AggregateId,
        Guid TenantId,
        Guid SalesOrderId,
        Guid CustomerId,
        DateTime IssueDate,
        DateTime DueDate,
        decimal TotalAmount,
        List<InvoiceLineItem> LineItems
    ) : DomainEventBase(AggregateId);
}
