using System;

namespace StorIA.Core.Domain.Events
{
    /// <summary>
    /// Provides a base implementation for domain events.
    /// </summary>
    /// <remarks>
    /// Defined as a record to ensure immutability and value-based equality.
    /// Automatically generates a unique <see cref="EventId"/> and sets the <see cref="OccurredOn"/> timestamp.
    /// </remarks>
    /// <param name="AggregateId">The unique identifier of the aggregate root.</param>
    public abstract record DomainEventBase(Guid AggregateId) : IDomainEvent
    {
        /// <summary>
        /// Gets the unique identifier of the event.
        /// </summary>
        public Guid EventId { get; } = Guid.NewGuid();

        /// <summary>
        /// Gets the UTC timestamp when the event occurred.
        /// </summary>
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
