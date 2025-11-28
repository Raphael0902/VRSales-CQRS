using StorIA.Core.Domain.Events;

namespace StorIA.Infrastructure.EventSourcing.Upcasting
{
    /// <summary>
    /// Defines the contract for an Event Upcaster component.
    /// An upcaster encapsulates the logic to migrate an event from one version schema to the next.
    /// </summary>
    public interface IUpcaster
    {
        /// <summary>
        /// The version of the event schema that this upcaster accepts as input.
        /// </summary>
        int FromVersion { get; }

        /// <summary>
        /// The version of the event schema that this upcaster produces as output.
        /// </summary>
        int ToVersion { get; }

        /// <summary>
        /// The canonical name of the event type (without version suffix).
        /// </summary>
        string EventTypeName { get; }

        /// <summary>
        /// Performs the transformation logic.
        /// </summary>
        /// <param name="oldEvent">The input event instance.</param>
        /// <returns>The transformed event instance (new version).</returns>
        IDomainEvent Upcast(IDomainEvent oldEvent);
    }
}
