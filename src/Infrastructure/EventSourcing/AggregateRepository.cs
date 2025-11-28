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
using System.Linq;
using System.Threading.Tasks;

using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;

namespace StorIA.Infrastructure.EventSourcing
{
    /// <summary>
    /// Generic repository for managing the lifecycle of Event Sourced Aggregates.
    /// Handles rehydration from history, snapshot application, and persistence of new events.
    /// </summary>
    /// <typeparam name="T">The type of the Aggregate Root.</typeparam>
    public class AggregateRepository<T> : IAggregateRepository<T> where T : AggregateRoot, new()
    {
        private readonly IEventStore _eventStore;
        private readonly IUserResolverService _userResolverService;
        private readonly IReadFrequencyTracker _readFrequencyTracker;

        // TODO: Externalize configuration.
        private const int SnapshotFrequency = 100;

        /// <summary>
        /// Initializes a new instance of the <see cref="AggregateRepository{T}"/>.
        /// </summary>
        /// <param name="eventStore">The underlying event storage engine.</param>
        /// <param name="userResolverService">Service to identify the actor modifying the aggregate.</param>
        /// <param name="readFrequencyTracker">Telemetry for adaptive snapshotting optimization.</param>
        public AggregateRepository(IEventStore eventStore, IUserResolverService userResolverService, IReadFrequencyTracker readFrequencyTracker)
        {
            _eventStore = eventStore ?? throw new ArgumentNullException(nameof(eventStore));
            _userResolverService = userResolverService ?? throw new ArgumentNullException(nameof(userResolverService));
            _readFrequencyTracker = readFrequencyTracker ?? throw new ArgumentNullException(nameof(readFrequencyTracker));
        }

        /// <summary>
        /// Rehydrates an aggregate from its event stream.
        /// </summary>
        /// <param name="id">The unique identifier of the aggregate.</param>
        /// <returns>The fully restored aggregate, or null if not found.</returns>
        /// <remarks>
        /// <para>
        /// <b>Optimization:</b>
        /// 1. Tries to load the latest snapshot.
        /// 2. Loads only events that occurred <i>after</i> the snapshot version.
        /// 3. Tracks read frequency to feed the adaptive snapshotting heuristic.
        /// </para>
        /// </remarks>
        public async Task<T?> GetByIdAsync(Guid id)
        {
            // Telemetry Hook
            await _readFrequencyTracker.TrackReadAsync(id);

            var aggregate = new T();

            // 1. Apply Snapshot
            var snapshot = await _eventStore.GetLatestSnapshotAsync(id);
            if (snapshot != null)
            {
                aggregate.RestoreFromSnapshot(snapshot);
            }

            // 2. Replay Events
            var fromVersion = snapshot?.Version ?? 0;
            var events = await _eventStore.GetEventsForAggregateAsync(id, fromVersion);

            if (!events.Any() && snapshot == null)
            {
                return null;
            }

            aggregate.LoadFromHistory(events);

            return aggregate;
        }

        /// <summary>
        /// Persists changes made to an aggregate.
        /// </summary>
        /// <param name="aggregate">The modified aggregate root.</param>
        /// <exception cref="InvalidOperationException">Thrown if no valid user context exists (Audit requirement).</exception>
        public async Task SaveAsync(T aggregate)
        {
            if (aggregate == null) throw new ArgumentNullException(nameof(aggregate));

            var uncommittedEvents = aggregate.GetUncommittedEvents().ToList();
            if (!uncommittedEvents.Any())
            {
                return;
            }

            var currentUserId = _userResolverService.GetUserId();
            // Invariant: Every write must be attributable to a user (or system actor).
            if (currentUserId == Guid.Empty)
            {
                throw new InvalidOperationException("Cannot save events without a valid user context.");
            }

            var expectedVersion = aggregate.Version - uncommittedEvents.Count();

            // 1. Persist Events (Atomic with Outbox)
            await _eventStore.SaveEventsAsync(aggregate.Id, uncommittedEvents, expectedVersion, currentUserId);

            // 2. Inline Snapshotting Strategy (Simple)
            // Checks if version crosses the static threshold.
            if (aggregate.Version % SnapshotFrequency == 0)
            {
                var snapshot = aggregate.CreateSnapshot();
                if (snapshot != null)
                {
                    await _eventStore.SaveSnapshotAsync(snapshot, aggregate.GetType());
                }
            }

            aggregate.MarkEventsAsCommitted();
        }

        /// <summary>
        /// Retrieves the raw event history (useful for audit or debugging).
        /// </summary>
        public async Task<IEnumerable<StorIA.Core.Domain.Events.IDomainEvent>> GetEventHistoryAsync(Guid id)
        {
            var events = await _eventStore.GetEventsForAggregateAsync(id);
            return events;
        }
    }
}
