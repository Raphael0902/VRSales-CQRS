/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 * Original File Author: Pedro Henrique (phkaiser13)
 *
 * License:
 *   Licensed under the Apache License, Version 2.0 (the "License");
 *   you may not use this file except in compliance with the License.
 *   You may obtain a copy of the License at:
 *       http://www.apache.org/licenses/LICENSE-2.0
 *   This software is distributed on an "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS
 *   OF ANY KIND, either express or implied. See the License for the specific language 
 *   governing permissions and limitations under the License.
 *
 * Distribution & Contribution:
 *   This project is open-source and contributions are welcome. Please visit 
 *   https://github.com/phkaiser13/Storia-LITE for documentation, issue tracking, and contribution guidelines.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;

using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;
using StorIA.Core.Domain.Events;
using StorIA.Core.Domain.Snapshots;
using StorIA.Infrastructure.EventSourcing.Upcasting;
using StorIA.Infrastructure.Persistence.EntityFrameworkCore;

namespace StorIA.Infrastructure.EventSourcing
{
    /// <summary>
    /// The core Append-Only persistence engine for the Event Sourcing architecture.
    /// Manages the lifecycle of domain events: persisting, loading, upcasting, and archiving.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Concurrency Control:</b>
    /// Implements Optimistic Concurrency Control (OCC) using event version numbers.
    /// If the expected version does not match the current stream tip, a <see cref="DbUpdateConcurrencyException"/> is thrown.
    /// </para>
    /// <para>
    /// <b>Schema Evolution:</b>
    /// Applies the <see cref="UpcasterManager"/> pipeline on load. This allows legacy event schemas (v1) to be
    /// transformed in-memory to the current domain model version (vN) without altering the immutable history.
    /// </para>
    /// <para>
    /// <b>Transactional Outbox:</b>
    /// Atomically persists <see cref="OutboxMessage"/> records alongside the <see cref="StoredEvent"/> to ensure
    /// reliable downstream processing (e.g., publishing to RabbitMQ) even if the process crashes.
    /// </para>
    /// </remarks>
    public class EventStore : IEventStore
    {
        private readonly AppDbContext _context;
        private readonly UpcasterManager _upcasterManager;
        private readonly IEventArchiver _eventArchiver;

        /// <summary>
        /// Initializes a new instance of the <see cref="EventStore"/>.
        /// </summary>
        /// <param name="context">The EF Core database context.</param>
        /// <param name="eventArchiver">Service for retrieving cold/archived events.</param>
        public EventStore(AppDbContext context, IEventArchiver eventArchiver)
        {
            _context = context;
            _upcasterManager = new UpcasterManager();
            _eventArchiver = eventArchiver;
        }

        /// <summary>
        /// Persists a batch of new domain events for a specific aggregate.
        /// </summary>
        /// <param name="aggregateId">The target aggregate ID.</param>
        /// <param name="events">The sequence of events to append.</param>
        /// <param name="expectedVersion">The version of the aggregate *before* these events are applied. Used for OCC.</param>
        /// <param name="userId">The ID of the user performing the action (Audit Trail).</param>
        /// <exception cref="DbUpdateConcurrencyException">Thrown if <paramref name="expectedVersion"/> does not match the DB state.</exception>
        public async Task SaveEventsAsync(Guid aggregateId, IEnumerable<IDomainEvent> events, int expectedVersion, Guid userId)
        {
            var eventList = events.ToList();

            // Optimistic Concurrency Check (OCC)
            var currentVersion = (await _context.StoredEvents
                                     .Where(e => e.AggregateId == aggregateId)
                                     .OrderByDescending(e => e.Version)
                                     .FirstOrDefaultAsync())?.Version ?? 0;

            if (expectedVersion != -1 && currentVersion != expectedVersion)
            {
                throw new DbUpdateConcurrencyException($"Concurrency conflict for aggregate {aggregateId}. Expected version: {expectedVersion}, but found: {currentVersion}.");
            }

            var version = expectedVersion;
            foreach (var domainEvent in eventList)
            {
                version++;
                var eventType = domainEvent.GetType().Name;
                var data = JsonSerializer.Serialize(domainEvent, domainEvent.GetType());

                // Note: SchemaVersion defaults to 1. Advanced versioning would inject this from attributes.
                var storedEvent = new StoredEvent(aggregateId, eventType, userId, version, 1, data);
                _context.StoredEvents.Add(storedEvent);

                // --- OUTBOX PATTERN ---
                // We persist the message intent in the same transaction as the state change.
                var assemblyQualifiedName = domainEvent.GetType().AssemblyQualifiedName
                    ?? throw new InvalidOperationException($"Could not determine AssemblyQualifiedName for event type {domainEvent.GetType().Name}");

                var outboxMessage = new OutboxMessage(
                    assemblyQualifiedName,
                    JsonSerializer.Serialize(domainEvent, domainEvent.GetType()),
                    DateTime.UtcNow
                );
                _context.OutboxMessages.Add(outboxMessage);
            }
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Reconstructs the full history of an aggregate.
        /// </summary>
        /// <param name="aggregateId">The aggregate ID.</param>
        /// <returns>An ordered list of domain events.</returns>
        /// <remarks>
        /// Implements a fallback strategy:
        /// 1. Check "Hot" storage (SQL Database).
        /// 2. If empty, check "Cold" storage (Blob/File Archive).
        /// </remarks>
        public async Task<List<IDomainEvent>> GetEventsForAggregateAsync(Guid aggregateId)
        {
            var events = new List<IDomainEvent>();

            // 1. Hot Path
            var storedEvents = await _context.StoredEvents
                .Where(e => e.AggregateId == aggregateId)
                .OrderBy(e => e.Version)
                .ToListAsync();

            // 2. Cold Path
            if (!storedEvents.Any())
            {
                var archivedEvents = await _eventArchiver.GetArchivedEventsAsync(aggregateId);
                if (!archivedEvents.Any()) return events;

                return DeserializeAndUpcastEvents(archivedEvents);
            }

            return DeserializeAndUpcastEvents(storedEvents);
        }

        /// <summary>
        /// Reconstructs the history of an aggregate starting from a specific version (e.g., after a snapshot).
        /// </summary>
        /// <param name="aggregateId">The aggregate ID.</param>
        /// <param name="fromVersion">The version number to start after (exclusive).</param>
        /// <returns>An ordered list of domain events.</returns>
        public async Task<List<IDomainEvent>> GetEventsForAggregateAsync(Guid aggregateId, int fromVersion)
        {
            var storedEvents = await _context.StoredEvents
                .Where(e => e.AggregateId == aggregateId && e.Version > fromVersion)
                .OrderBy(e => e.Version)
                .ToListAsync();

            if (!storedEvents.Any())
            {
                return new List<IDomainEvent>();
            }

            return DeserializeAndUpcastEvents(storedEvents);
        }

        /// <summary>
        /// Helper to handle deserialization and apply the upcasting pipeline.
        /// </summary>
        private List<IDomainEvent> DeserializeAndUpcastEvents(IEnumerable<StoredEvent> storedEvents)
        {
            var events = new List<IDomainEvent>();
            // Cache reflection results for performance (could be moved to static or singleton service)
            var eventTypes = AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(a => a.GetTypes())
                .Where(t => typeof(IDomainEvent).IsAssignableFrom(t) && !t.IsInterface)
                .ToDictionary(t => t.Name, t => t);

            foreach (var storedEvent in storedEvents)
            {
                if (eventTypes.TryGetValue(storedEvent.EventType, out var eventType))
                {
                    var domainEvent = JsonSerializer.Deserialize(storedEvent.Data, eventType) as IDomainEvent;
                    if (domainEvent != null)
                    {
                        // Apply Schema Evolution logic
                        var upcastedEvent = _upcasterManager.Upcast(domainEvent);
                        events.Add(upcastedEvent);
                    }
                }
                else
                {
                    // Fail hard if event types are missing to prevent partial state reconstruction.
                    throw new TypeLoadException($"Event type '{storedEvent.EventType}' could not be found during deserialization.");
                }
            }
            return events;
        }

        /// <summary>
        /// Retrieves all events in the system. Use with caution (Admin/Debug only).
        /// </summary>
        public async Task<IEnumerable<IDomainEvent>> GetAllEventsAsync()
        {
            var storedEvents = await _context.StoredEvents
                .OrderBy(e => e.Timestamp)
                .AsNoTracking() // Read-only optimization
                .ToListAsync();

            if (!storedEvents.Any())
            {
                return Enumerable.Empty<IDomainEvent>();
            }

            return DeserializeAndUpcastEvents(storedEvents);
        }

        /// <summary>
        /// Retrieves the most recent snapshot for an aggregate to optimize loading time.
        /// </summary>
        public async Task<Snapshot?> GetLatestSnapshotAsync(Guid aggregateId)
        {
            var snapshotData = await _context.Snapshots
                .Where(s => s.AggregateId == aggregateId)
                .OrderByDescending(s => s.Version)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (snapshotData == null)
            {
                return null;
            }

            return new Snapshot(snapshotData.AggregateId, snapshotData.Version, snapshotData.Data);
        }

        /// <summary>
        /// Persists a new snapshot.
        /// </summary>
        public async Task SaveSnapshotAsync(Snapshot snapshot, Type aggregateType)
        {
            var snapshotData = new SnapshotData(
                snapshot.AggregateId,
                snapshot.Version,
                aggregateType,
                snapshot.State);

            _context.Snapshots.Add(snapshotData);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Identifies aggregates that have exceeded the event count threshold since their last snapshot.
        /// Used by background workers to trigger snapshot generation.
        /// </summary>
        /// <param name="versionThreshold">The delta of events to trigger a snapshot.</param>
        /// <returns>A list of Aggregate IDs.</returns>
        public async Task<IEnumerable<Guid>> GetAggregatesNeedingSnapshotsAsync(int versionThreshold)
        {
            // Efficient query using GroupJoin to compare event tip vs snapshot tip.
            var latestSnapshotsQuery = _context.Snapshots
                .GroupBy(s => s.AggregateId)
                .Select(g => new
                {
                    AggregateId = g.Key,
                    LastSnapshotVersion = g.Max(s => s.Version)
                });

            var aggregatesQuery = _context.StoredEvents
                .GroupBy(e => e.AggregateId)
                .Select(g => new
                {
                    AggregateId = g.Key,
                    LastEventVersion = g.Max(e => e.Version)
                })
                .GroupJoin(
                    latestSnapshotsQuery,
                    events => events.AggregateId,
                    snapshots => snapshots.AggregateId,
                    (events, snapshots) => new { events, snapshots }
                )
                .SelectMany(
                    joinResult => joinResult.snapshots.DefaultIfEmpty(),
                    (joinResult, snapshot) => new
                    {
                        AggregateId = joinResult.events.AggregateId,
                        EventsSinceSnapshot = joinResult.events.LastEventVersion - (snapshot != null ? snapshot.LastSnapshotVersion : 0)
                    }
                )
                .Where(result => result.EventsSinceSnapshot >= versionThreshold)
                .Select(result => result.AggregateId);

            return await aggregatesQuery.ToListAsync();
        }
    }
}
