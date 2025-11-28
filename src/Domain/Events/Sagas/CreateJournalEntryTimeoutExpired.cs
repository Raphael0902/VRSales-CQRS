using System;

namespace StorIA.Core.Domain.Events.Sagas
{
    /// <summary>
    /// Message contract indicating that the journal entry creation step in a saga timed out.
    /// </summary>
    /// <param name="CorrelationId">The unique identifier correlating the saga transaction.</param>
    public record CreateJournalEntryTimeoutExpired(Guid CorrelationId);
}
