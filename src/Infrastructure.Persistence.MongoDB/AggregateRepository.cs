using System;
using System.Linq;
using System.Threading.Tasks;

using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;

namespace StorIA.Infrastructure.Persistence.MongoDB
{
    /// <summary>
    /// Provides a generic repository implementation for managing <see cref="AggregateRoot"/> persistence
    /// using Event Sourcing on top of MongoDB.
    /// </summary>
    /// <typeparam name="T">
    /// The specific type of the aggregate root. Must inherit from <see cref="AggregateRoot"/>
    /// and possess a parameterless constructor.
    /// </typeparam>
    /// <remarks>
    /// This repository orchestrates the reconstruction of aggregates from their event history (rehydration)
    /// and the persistence of new state changes as atomic events. It leverages a snapshotting mechanism
    /// to optimize read performance for long-lived streams.
    ///
    /// <para>
    /// <strong>Key Responsibilities:</strong>
    /// <list type="bullet">
    /// <item><description>Rehydrating aggregates by replaying events.</description></item>
    /// <item><description>Persisting uncommitted events to the <see cref="IEventStore"/>.</description></item>
    /// <item><description>Managing snapshot creation based on event count thresholds.</description></item>
    /// </list>
    /// </para>
    /// </remarks>
    /// <threadsafety>
    /// Instance members are not guaranteed to be thread-safe. Each request should use a distinct repository instance,
    /// typically scoped to the current HTTP request or Unit of Work.
    /// </threadsafety>
    public class AggregateRepository<T> : IAggregateRepository<T> where T : AggregateRoot, new()
    {
        private readonly IEventStore _eventStore;

        // Retained to ensure the transaction lifecycle is respected, although not directly used for query operations here.
        private readonly IUnitOfWork _unitOfWork;

        // SNAPSHOT STRATEGY:
        // A simple fixed-frequency strategy. For production systems with high variability,
        // consider an adaptive strategy based on time or event payload size.
        private const int SnapshotFrequency = 10;

        /// <summary>
        /// Initializes a new instance of the <see cref="AggregateRepository{T}"/> class.
        /// </summary>
        /// <param name="eventStore">The low-level storage mechanism for events and snapshots.</param>
        /// <param name="unitOfWork">The unit of work context ensuring transactional consistency.</param>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="eventStore"/> or <paramref name="unitOfWork"/> is null.</exception>
        public AggregateRepository(IEventStore eventStore, IUnitOfWork unitOfWork)
        {
            _eventStore = eventStore ?? throw new ArgumentNullException(nameof(eventStore));
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        /// <summary>
        /// Reconstructs an aggregate root by loading its latest snapshot (if available)
        /// and replaying subsequent events.
        /// </summary>
        /// <param name="id">The unique identifier of the aggregate to retrieve.</param>
        /// <returns>
        /// The fully rehydrated aggregate instance, or <c>null</c> if no history exists for the provided ID.
        /// </returns>
        /// <exception cref="ArgumentException">Thrown if the <paramref name="id"/> is empty.</exception>
        /// <performance>
        /// <para>
        /// Complexity: O(N) where N is the number of events since the last snapshot.
        /// </para>
        /// <para>
        /// Snapshotting caps N to <see cref="SnapshotFrequency"/> in the average case, ensuring
        /// predictable load times even for aggregates with thousands of historical events.
        /// </para>
        /// </performance>
        public async Task<T?> GetByIdAsync(Guid id)
        {
            if (id == Guid.Empty) throw new ArgumentException("Aggregate ID cannot be empty.", nameof(id));

            var aggregate = new T();

            // FAST PATH: Try to load from the latest snapshot first to reduce the number of events to replay.
            var snapshot = await _eventStore.GetLatestSnapshotAsync(id);
            int fromVersion = 0;

            if (snapshot != null)
            {
                aggregate.RestoreFromSnapshot(snapshot);
                fromVersion = snapshot.Version;
            }

            // LOAD DELTA: Fetch only events that occurred after the snapshot version.
            var events = await _eventStore.GetEventsForAggregateAsync(id, fromVersion);

            if (events.Any())
            {
                aggregate.LoadFromHistory(events);
            }
            else if (snapshot == null)
            {
                // Edge Case: No snapshot and no events means the aggregate doesn't exist.
                // Returning null allows the service layer to handle "Not Found" scenarios.
                return null;
            }

            return aggregate;
        }

        /// <summary>
        /// Persists changes made to the aggregate root, appending new events to the store
        /// and optionally creating a new snapshot.
        /// </summary>
        /// <param name="aggregate">The aggregate root containing uncommitted events.</param>
        /// <returns>A task representing the asynchronous save operation.</returns>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="aggregate"/> is null.</exception>
        /// <exception cref="InvalidOperationException">
        /// Thrown by the underlying <see cref="IEventStore"/> if an optimistic concurrency conflict is detected.
        /// </exception>
        /// <remarks>
        /// <para>
        /// This method enforces <strong>Optimistic Concurrency Control</strong> via the event stream version.
        /// If the version in the database has advanced beyond the aggregate's expected version, the save will fail.
        /// </para>
        /// <para>
        /// <strong>Side Effects:</strong>
        /// <list type="bullet">
        /// <item><description>Clears uncommitted events from the aggregate upon success.</description></item>
        /// <item><description>May generate a new snapshot record.</description></item>
        /// </list>
        /// </para>
        /// </remarks>
        public async Task SaveAsync(T aggregate)
        {
            if (aggregate == null) throw new ArgumentNullException(nameof(aggregate));

            var uncommittedEvents = aggregate.GetUncommittedEvents();
            if (!uncommittedEvents.Any())
            {
                // NO-OP: No state changes detected, so no IO operation is required.
                return;
            }

            // TODO: Integrate with IStoriaPrincipalResolver to get the real user ID.
            // Using Guid.Empty temporarily as per current architectural phase constraints.
            var userId = Guid.Empty;

            // ATOMIC COMMIT:
            // Save events verifying that the aggregate's base version matches the store's current version.
            // The expected version is (CurrentVersion - NewEventsCount).
            await _eventStore.SaveEventsAsync(aggregate.Id, uncommittedEvents, aggregate.Version - uncommittedEvents.Count(), userId);

            // SNAPSHOT HEURISTIC:
            // Check if we crossed a multiple of the snapshot frequency.
            // E.g., if Version 20 was reached and Frequency is 10, we snapshot.
            if (aggregate.Version % SnapshotFrequency < uncommittedEvents.Count())
            {
                var snapshot = aggregate.CreateSnapshot();
                if (snapshot != null)
                {
                    // Fire-and-forget or await?
                    // We await to ensure data consistency, even though snapshot loss is recoverable.
                    await _eventStore.SaveSnapshotAsync(snapshot, typeof(T));
                }
            }

            // Post-condition: Aggregate is now in sync with the persistent store.
            aggregate.MarkEventsAsCommitted();
        }

        /// <summary>
        /// Retrieves the complete history of domain events for a specific aggregate.
        /// </summary>
        /// <param name="id">The unique identifier of the aggregate.</param>
        /// <returns>
        /// A collection of all domain events associated with the aggregate, ordered by sequence/version.
        /// </returns>
        /// <remarks>
        /// Useful for audit trails, debugging, or rebuilding read models from scratch.
        /// Not intended for standard business logic flow due to potential performance costs on large streams.
        /// </remarks>
        public async Task<IEnumerable<StorIA.Core.Domain.Events.IDomainEvent>> GetEventHistoryAsync(Guid id)
        {
            // Delegates directly to the event store without snapshot optimization
            // as the intent is to see the raw history.
            return await _eventStore.GetEventsForAggregateAsync(id);
        }
    }
}
