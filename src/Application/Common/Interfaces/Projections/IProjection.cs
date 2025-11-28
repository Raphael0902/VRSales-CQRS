using System.Threading.Tasks;

using StorIA.Core.Domain.Events;

namespace StorIA.Core.Application.Common.Interfaces.Projections
{
    /// <summary>
    /// Defines the contract for a projection, a core component in a CQRS/ES architecture
    /// responsible for building and maintaining read models from a stream of domain events.
    /// </summary>
    /// <remarks>
    /// Projections are consumers of domain events. Each projection is specialized to handle
    /// a subset of events and use them to update a specific denormalized read model. This model
    /// is then optimized for a particular query or view in the application.
    ///
    /// The system's <c>ProjectionManager</c> is responsible for discovering all implementations
    /// of this interface and dispatching domain events to them. Implementations should use
    /// pattern matching or type checks on the incoming event to decide how to update their
    /// target read model.
    /// </remarks>
    /// <threadsafety>
    /// Implementations of this interface are not required to be thread-safe. The projection
    /// manager that invokes them is responsible for ensuring sequential, non-concurrent
    /// processing of events for a given aggregate to maintain consistency.
    /// </threadsafety>
    public interface IProjection
    {
        /// <summary>
        /// Asynchronously handles a domain event and updates the corresponding read model.
        /// </summary>
        /// <param name="event">
        /// The domain event to be processed. This is the base interface for all domain events,
        /// so implementations must cast this to the specific event types they are interested in.
        /// </param>
        /// <returns>A <see cref="Task"/> that represents the asynchronous handling operation.</returns>
        /// <remarks>
        /// The implementation should be idempotent. Handling the same event multiple times should
        /// produce the same final state for the read model. This is crucial for systems that
        /// might replay events for recovery or rebuilding read models.
        /// </remarks>
        Task HandleEvent(IDomainEvent @event);
    }
}
