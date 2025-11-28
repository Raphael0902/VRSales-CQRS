using System;

namespace StorIA.Core.Domain.Events
{
    /// <summary>
    /// Event raised when an item is logically deleted from the system.
    /// </summary>
    /// <param name="AggregateId">The unique identifier of the deleted item.</param>
    public record ItemDeletedEvent(Guid AggregateId) : DomainEventBase(AggregateId);
}
