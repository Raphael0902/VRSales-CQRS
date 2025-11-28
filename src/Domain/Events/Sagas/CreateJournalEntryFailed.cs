using System;

namespace StorIA.Core.Domain.Events.Sagas
{
    /// <summary>
    /// Message contract indicating that the journal entry creation step in a saga failed.
    /// </summary>
    /// <param name="CorrelationId">The unique identifier correlating the saga transaction.</param>
    /// <param name="Reason">The reason for the failure.</param>
    public record CreateJournalEntryFailed(Guid CorrelationId, string Reason);
}
