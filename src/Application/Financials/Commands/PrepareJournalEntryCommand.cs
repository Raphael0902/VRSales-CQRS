using System;

using MediatR;

namespace StorIA.Core.Application.Financials.Commands
{
    /// <summary>
    /// Represents a command to prepare a standardized journal entry based on a business event, such as a sales order.
    /// </summary>
    /// <remarks>
    /// This command acts as a factory for creating journal entries from other domain events.
    /// Instead of requiring the caller to know the specific debit/credit accounts, this command
    /// takes high-level information (like an Order ID and amount) and uses a predefined template
    /// to generate the correct, balanced <see cref="CreateJournalEntryCommand"/>. This promotes
    /// consistency and encapsulates accounting logic. For example, it might debit "Accounts Receivable"
    /// and credit "Sales Revenue" for a given order.
    /// </remarks>
    public class PrepareJournalEntryCommand : IRequest
    {
        public Guid TenantId { get; set; }
        public Guid OrderId { get; set; }
        public decimal TotalAmount { get; set; }
        public Guid CorrelationId { get; set; }

        public PrepareJournalEntryCommand(Guid tenantId, Guid orderId, decimal totalAmount, Guid correlationId)
        {
            TenantId = tenantId;
            OrderId = orderId;
            TotalAmount = totalAmount;
            CorrelationId = correlationId;
        }
    }
}
