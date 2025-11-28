using System;

namespace StorIA.Core.Domain.Events
{
    /// <summary>
    /// Event raised when an item's name is updated.
    /// </summary>
    /// <param name="AggregateId">The unique identifier of the item.</param>
    /// <param name="NewName">The new name of the item.</param>
    public record ItemNameUpdatedEvent(Guid AggregateId, string NewName) : DomainEventBase(AggregateId);
}
