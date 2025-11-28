using System;

namespace StorIA.Core.Domain.Events.Financials
{
    /// <summary>
    /// Event raised when a new journal entry is created in the General Ledger.
    /// </summary>
    /// <param name="AggregateId">The unique identifier of the journal entry.</param>
    /// <param name="TenantId">The tenant identifier.</param>
    /// <param name="Date">The date of the entry.</param>
    /// <param name="Description">The description of the entry.</param>
    public record JournalEntryCreated(
        Guid AggregateId,
        Guid TenantId,
        DateTime Date,
        string Description
    ) : DomainEventBase(AggregateId);
}
