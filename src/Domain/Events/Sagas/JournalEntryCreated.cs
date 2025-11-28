using System;

namespace StorIA.Core.Domain.Events.Sagas
{
    /// <summary>
    /// Message contract indicating that a journal entry was successfully created within a saga context.
    /// </summary>
    /// <remarks>
    /// This is distinct from the domain event <see cref="StorIA.Core.Domain.Events.Financials.JournalEntryCreated"/>.
    /// It is used specifically for saga orchestration flow.
    /// </remarks>
    /// <param name="CorrelationId">The unique identifier correlating the saga transaction.</param>
    public record JournalEntryCreated(Guid CorrelationId);
}
