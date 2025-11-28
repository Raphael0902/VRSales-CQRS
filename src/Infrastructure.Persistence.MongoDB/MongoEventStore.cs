using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Threading.Tasks;

using MongoDB.Driver;

using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Events;
using StorIA.Core.Domain.Snapshots;

namespace StorIA.Infrastructure.Persistence.MongoDB
{
    /// <summary>
    /// Implements the <see cref="IEventStore"/> interface using MongoDB as the persistence engine.
    /// Responsible for appending events, retrieving event streams, and managing snapshots.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <strong>Concurrency Strategy:</strong>
    /// Implements Optimistic Concurrency Control (OCC) by checking the aggregate's version
    /// against the stored stream version before appending.
    /// </para>
    /// <para>
    /// <strong>Transaction Support:</strong>
    /// Integrates with <see cref="MongoUnitOfWork"/> to enlist operations in active MongoDB client sessions.
    /// </para>
    /// <para>
    /// <strong>Serialization:</strong>
    /// Uses <see cref="System.Text.Json"/> to serialize event payloads.
    /// Warning: Renaming event classes or moving them between namespaces will break deserialization
    /// unless migration scripts or custom binders are used.
    /// </para>
    /// </remarks>
    public class MongoEventStore : IEventStore
    {
        private readonly IMongoCollection<EventStreamDocument> _eventStreamCollection;
        private readonly IMongoCollection<SnapshotDocument> _snapshotCollection;

        // SERIALIZATION CONFIG:
        // Configured for compact storage (no indentation) and cleaner null handling.
        private static readonly JsonSerializerOptions _jsonSerializerOptions = new()
        {
            WriteIndented = false,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        };

        private readonly MongoUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="MongoEventStore"/> class.
        /// </summary>
        /// <param name="context">The MongoDB context for accessing collections.</param>
        /// <param name="unitOfWork">The Unit of Work for session management.</param>
        /// <exception cref="InvalidCastException">Thrown if the provided <paramref name="unitOfWork"/> is not of type <see cref="MongoUnitOfWork"/>.</exception>
        public MongoEventStore(MongoContext context, IUnitOfWork unitOfWork)
        {
            _eventStreamCollection = context.GetCollection<EventStreamDocument>("EventStreams");
            _snapshotCollection = context.GetCollection<SnapshotDocument>("Snapshots");

            // DEPENDENCY CHECK:
            // We require the concrete MongoUnitOfWork to access the MongoDB specific session handle.
            // This casts safely or throws to enforce architectural consistency.
            _unitOfWork = unitOfWork as MongoUnitOfWork ?? throw new InvalidCastException("MongoEventStore requires a MongoUnitOfWork implementation.");
        }

        /// <summary>
        /// Retrieves the entire event history for a given aggregate.
        /// </summary>
        /// <param name="aggregateId">The unique identifier of the aggregate.</param>
        /// <returns>
        /// A list of domain events ordered by their sequence of occurrence.
        /// Returns an empty list if no stream is found.
        /// </returns>
        public async Task<List<IDomainEvent>> GetEventsForAggregateAsync(Guid aggregateId)
        {
            var streamDoc = await _eventStreamCollection.Find(x => x.Id == aggregateId).SingleOrDefaultAsync();

            // MAP & FILTER:
            // Deserializes events and filters out any that fail to deserialize (e.g., due to code evolution/breaking changes).
            return streamDoc?.Events.Select(DeserializeEvent).Where(e => e is not null).Select(e => e!).ToList() ?? new List<IDomainEvent>();
        }

        /// <summary>
        /// Retrieves events for an aggregate starting from a specific version.
        /// </summary>
        /// <param name="aggregateId">The unique identifier of the aggregate.</param>
        /// <param name="fromVersion">The version number after which events should be loaded.</param>
        /// <returns>
        /// A list of domain events with a version strictly greater than <paramref name="fromVersion"/>.
        /// </returns>
        /// <remarks>
        /// Typically used when loading an aggregate on top of a snapshot.
        /// </remarks>
        public async Task<List<IDomainEvent>> GetEventsForAggregateAsync(Guid aggregateId, int fromVersion)
        {
            var streamDoc = await _eventStreamCollection.Find(x => x.Id == aggregateId).SingleOrDefaultAsync();

            return streamDoc?.Events
                .Where(e => e.Version > fromVersion)
                .Select(DeserializeEvent)
                .Where(e => e is not null)
                .Select(e => e!)
                .ToList() ?? new List<IDomainEvent>();
        }

        /// <summary>
        /// Appends a batch of new events to the aggregate's event stream.
        /// </summary>
        /// <param name="aggregateId">The unique identifier of the aggregate.</param>
        /// <param name="events">The collection of domain events to persist.</param>
        /// <param name="expectedVersion">
        /// The expected version of the aggregate in the database.
        /// Used for Optimistic Concurrency Control.
        /// </param>
        /// <param name="userId">The ID of the user responsible for the action (audit context).</param>
        /// <exception cref="InvalidOperationException">
        /// Thrown if the <paramref name="expectedVersion"/> does not match the stored version, indicating a race condition.
        /// </exception>
        public async Task SaveEventsAsync(Guid aggregateId, IEnumerable<IDomainEvent> events, int expectedVersion, Guid userId)
        {
            var streamDoc = await _eventStreamCollection.Find(x => x.Id == aggregateId).SingleOrDefaultAsync();

            // CONCURRENCY CHECK:
            // Verify that the state of the stream matches the expectation of the command handler.
            if (streamDoc == null)
            {
                if (expectedVersion != 0)
                {
                    throw new InvalidOperationException("Concurrency conflict: Aggregate does not exist but expected version was not 0.");
                }
                streamDoc = new EventStreamDocument { Id = aggregateId, Version = 0, Events = new List<StoredEvent>() };
            }
            else if (streamDoc.Version != expectedVersion)
            {
                throw new InvalidOperationException($"Concurrency conflict: Expected version {expectedVersion}, but was {streamDoc.Version}.");
            }

            var newVersion = expectedVersion;

            // BATCH PROCESSING:
            // Serialize and append all events to the in-memory document model.
            foreach (var domainEvent in events)
            {
                newVersion++;
                var assemblyQualifiedName = domainEvent.GetType().AssemblyQualifiedName
                                            ?? throw new InvalidOperationException($"Could not determine AssemblyQualifiedName for event type {domainEvent.GetType().Name}");

                var storedEvent = new StoredEvent(
                    aggregateId,
                    assemblyQualifiedName,
                    userId,
                    newVersion,
                    1, // Default protocol version
                    JsonSerializer.Serialize(domainEvent, domainEvent.GetType(), _jsonSerializerOptions)
                );
                streamDoc.Events.Add(storedEvent);
            }
            streamDoc.Version = newVersion;

            // ATOMIC COMMIT:
            // Replace the entire document. This works well for small to medium streams.
            // For very large streams, consider appending to a separate collection or using arrays update operators.

            // SESSION AWARENESS:
            // If a transaction is active, use it.
            if (_unitOfWork.CurrentSession != null)
            {
                await _eventStreamCollection.ReplaceOneAsync(
                    _unitOfWork.CurrentSession,
                    x => x.Id == aggregateId && x.Version == expectedVersion,
                    streamDoc,
                    new ReplaceOptions { IsUpsert = true }
                );
            }
            else
            {
                await _eventStreamCollection.ReplaceOneAsync(
                    x => x.Id == aggregateId && x.Version == expectedVersion,
                    streamDoc,
                    new ReplaceOptions { IsUpsert = true }
                );
            }
        }

        /// <summary>
        /// Retrieves the most recent snapshot for an aggregate, if one exists.
        /// </summary>
        /// <param name="aggregateId">The aggregate identifier.</param>
        /// <returns>The deserialized <see cref="Snapshot"/> object or null if none found.</returns>
        public async Task<Snapshot?> GetLatestSnapshotAsync(Guid aggregateId)
        {
            var snapshotDoc = await _snapshotCollection
                .Find(s => s.AggregateId == aggregateId)
                .SortByDescending(s => s.Version)
                .FirstOrDefaultAsync();

            return snapshotDoc == null ? null : DeserializeSnapshot(snapshotDoc);
        }

        /// <summary>
        /// Persists a snapshot of the aggregate state to optimize future loads.
        /// </summary>
        /// <param name="snapshot">The snapshot DTO.</param>
        /// <param name="aggregateType">The type of the aggregate being snapshotted.</param>
        /// <exception cref="InvalidOperationException">If serialization metadata is missing.</exception>
        public async Task SaveSnapshotAsync(Snapshot snapshot, Type aggregateType)
        {
            var aggregateTypeString = aggregateType.AssemblyQualifiedName
                                      ?? throw new InvalidOperationException($"Could not determine AssemblyQualifiedName for aggregate type {aggregateType.Name}");

            var snapshotDoc = new SnapshotDocument
            {
                Id = Guid.NewGuid(),
                AggregateId = snapshot.AggregateId,
                AggregateType = aggregateTypeString,
                Version = snapshot.Version,
                Timestamp = DateTime.UtcNow,
                Data = JsonSerializer.Serialize(snapshot, snapshot.GetType(), _jsonSerializerOptions)
            };

            // Snapshots are immutable records of state at a point in time. We always insert new ones.
            await _snapshotCollection.InsertOneAsync(snapshotDoc);
        }

        /// <summary>
        /// Reads all events from the store across all aggregates.
        /// </summary>
        /// <returns>An ordered enumerable of all system events.</returns>
        /// <remarks>
        /// <strong>Warning:</strong> This is a potentially heavy operation.
        /// Use with caution in production environments, primarily for replay/projection rebuild scenarios.
        /// </remarks>
        public async Task<IEnumerable<IDomainEvent>> GetAllEventsAsync()
        {
            var allEvents = new List<IDomainEvent>();

            // CURSOR ITERATION:
            // Use a cursor to stream results and minimize memory pressure, although we accumulate them here.
            // For true streaming, this method signature should return IAsyncEnumerable.
            using var cursor = await _eventStreamCollection.Find(_ => true).ToCursorAsync();
            while (await cursor.MoveNextAsync())
            {
                foreach (var streamDoc in cursor.Current)
                {
                    allEvents.AddRange(streamDoc.Events.Select(DeserializeEvent).Where(e => e is not null).Select(e => e!));
                }
            }
            return allEvents.OrderBy(e => e.OccurredOn);
        }

        /// <summary>
        /// Deserializes a stored event back into its specific domain event type.
        /// </summary>
        private IDomainEvent? DeserializeEvent(StoredEvent storedEvent)
        {
            var eventType = Type.GetType(storedEvent.EventType);
            if (eventType == null)
            {
                // RESILIENCE:
                // If a type was renamed or deleted, we can't load the event.
                // Returning null allows the stream loader to skip it (potentially dangerous if logic depends on it)
                // or handle it gracefully.
                return null;
            }

            if (JsonSerializer.Deserialize(storedEvent.Data, eventType, _jsonSerializerOptions) is IDomainEvent domainEvent)
            {
                return domainEvent;
            }

            return null;
        }

        /// <summary>
        /// Deserializes a snapshot document.
        /// </summary>
        private Snapshot? DeserializeSnapshot(SnapshotDocument snapshotDoc)
        {
            if (string.IsNullOrEmpty(snapshotDoc.AggregateType))
                return null;

            // TYPE RESOLUTION HEURISTIC:
            // Convention: AggregateName -> AggregateNameSnapshot
            // e.g., 'Order' -> 'OrderSnapshot'. This coupling is fragile but simple.
            var snapshotTypeName = snapshotDoc.AggregateType.Replace("Aggregate", "Snapshot");
            var snapshotType = Type.GetType(snapshotTypeName);

            if (snapshotType == null)
                return null;

            var snapshot = JsonSerializer.Deserialize(snapshotDoc.Data, snapshotType, _jsonSerializerOptions);

            return snapshot as Snapshot;
        }

        /// <summary>
        /// Identifies aggregates that qualify for a new snapshot.
        /// </summary>
        /// <param name="versionThreshold">The number of events since the last snapshot.</param>
        /// <returns>A collection of Aggregate IDs.</returns>
        /// <remarks>
        /// Currently not implemented for MongoDB provider.
        /// </remarks>
        public Task<IEnumerable<Guid>> GetAggregatesNeedingSnapshotsAsync(int versionThreshold)
        {
            // NO-OP:
            // This feature is not implemented for the MongoDB provider.
            // The adaptive snapshot service relies on the relational (EF Core) implementation query capabilities.
            return Task.FromResult(Enumerable.Empty<Guid>());
        }
    }

    /// <summary>
    /// Represents the persistent document structure for an aggregate's event stream.
    /// </summary>
    internal class EventStreamDocument
    {
        public Guid Id { get; set; } // Matches AggregateId
        public int Version { get; set; }
        public List<StoredEvent> Events { get; set; } = new();
    }

    /// <summary>
    /// Represents the persistent document structure for a snapshot.
    /// </summary>
    internal class SnapshotDocument
    {
        public Guid Id { get; set; }
        public Guid AggregateId { get; set; }
        public string AggregateType { get; set; } = string.Empty;
        public int Version { get; set; }
        public DateTime Timestamp { get; set; }
        public string Data { get; set; } = string.Empty;
    }
}
