using System;

namespace StorIA.Core.Domain.Events.Financials
{
    /// <summary>
    /// Event raised when a transaction line (debit/credit) is added to a journal entry.
    /// </summary>
    /// <param name="AggregateId">The unique identifier of the journal entry.</param>
    /// <param name="AccountId">The identifier of the affected account.</param>
    /// <param name="Debit">The debit amount.</param>
    /// <param name="Credit">The credit amount.</param>
    public record TransactionAddedToJournalEntry(
        Guid AggregateId,
        Guid AccountId,
        decimal Debit,
        decimal Credit
    ) : DomainEventBase(AggregateId);
}
