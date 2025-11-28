using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using StorIA.Core.Application.Common.Interfaces.Projections;
using StorIA.Core.Domain.Events;

namespace StorIA.Core.Application.Common.Services
{
    /// <summary>
    /// Manages and orchestrates the dispatching of domain events to all registered projections.
    /// </summary>
    /// <remarks>
    /// In a CQRS/ES system, after an aggregate root's state is changed, it emits domain events.
    /// This ProjectionManager acts as a central dispatcher. It is responsible for taking a single
    /// domain event and broadcasting it to all <see cref="IProjection"/> implementations that have
    /// been registered in the dependency injection container.
    ///
    /// This ensures that every part of the system that needs to build a read model from the event
    /// stream (i.e., every projection) will receive the event, allowing for the decentralized
    /// and parallel construction of various read models.
    /// </remarks>
    /// <threadsafety>
    /// This class is thread-safe when used as a scoped or transient service. The collection of
    /// projections is injected at construction and is not modified thereafter.
    /// </threadsafety>
    public class ProjectionManager
    {
        private readonly IEnumerable<IProjection> _projections;

        /// <summary>
        /// Initializes a new instance of the <see cref="ProjectionManager"/> class.
        /// </summary>
        /// <param name="projections">
        /// An enumeration of all <see cref="IProjection"/> instances discovered and resolved
        /// by the dependency injection container.
        /// </param>
        public ProjectionManager(IEnumerable<IProjection> projections)
        {
            _projections = projections;
        }

        /// <summary>
        /// Asynchronously dispatches a single domain event to all registered projections.
        /// </summary>
        /// <param name="event">The domain event to be dispatched.</param>
        /// <returns>A <see cref="Task"/> that represents the asynchronous dispatch operation.</returns>
        /// <remarks>
        /// The dispatching is done sequentially by iterating through the list of projections.
        /// While the handling within each projection is asynchronous, the manager awaits each one
        /// before proceeding to the next. For parallel dispatch, a <c>Task.WhenAll</c> approach
        /// could be used, but sequential processing is often preferred to simplify error handling
        /// and ensure a predictable order of operations if needed.
        /// </remarks>
        public async Task DispatchEvent(IDomainEvent @event)
        {
            foreach (var projection in _projections)
            {
                // Each projection is responsible for handling the event and updating its own read model.
                await projection.HandleEvent(@event);
            }
        }
    }
}
