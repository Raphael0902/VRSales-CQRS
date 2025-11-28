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
using System.Collections.Generic;
using StorIA.Core.Domain.Events;
using StorIA.Core.Domain.Snapshots;

namespace StorIA.Core.Domain.Entities
{
    /// <summary>
    /// Base class for Aggregate Roots in the Event Sourcing architecture.
    /// </summary>
    /// <remarks>
    /// Manages the application of domain events, versioning, and state reconstruction.
    /// </remarks>
    public abstract class AggregateRoot : BaseEntity, ISnapshotable
    {
        /// <summary>
        /// Gets the current version of the aggregate.
        /// Incremented for each applied event.
        /// </summary>
        public int Version { get; protected set; }

        /// <summary>
        /// Default constructor required for reflection and serialization.
        /// </summary>
        protected AggregateRoot() { }

        /// <summary>
        /// Applies a new event to the aggregate.
        /// </summary>
        /// <remarks>
        /// The state is updated via <see cref="When"/>, validated via <see cref="EnsureValidState"/>,
        /// and the event is added to the uncommitted list for persistence.
        /// </remarks>
        /// <param name="event">The domain event to apply.</param>
        protected void ApplyChange(IDomainEvent @event)
        {
            When(@event);
            EnsureValidState();
            AddDomainEvent(@event); // Use the method from the base class
            Version++;
        }

        /// <summary>
        /// Rehydrates the aggregate state from a history of past events.
        /// </summary>
        /// <remarks>
        /// Does NOT add events to the uncommitted list, as they are already persisted.
        /// </remarks>
        /// <param name="history">The sequence of events retrieved from the event store.</param>
        public void LoadFromHistory(IEnumerable<IDomainEvent> history)
        {
            foreach (var @event in history)
            {
                if (@event != null)
                {
                    When(@event);
                    Version++;
                }
            }
        }

        /// <summary>
        /// Routes the event to the appropriate handler to update the aggregate's internal state.
        /// </summary>
        /// <remarks>
        /// Must be implemented by concrete aggregates to handle specific event types.
        /// </remarks>
        /// <param name="event">The domain event to handle.</param>
        protected abstract void When(IDomainEvent @event);

        /// <summary>
        /// Validates the state of the aggregate after an event has been applied.
        /// </summary>
        /// <remarks>
        /// Override this method to enforce class invariants. Throws an exception if the state is invalid.
        /// </remarks>
        protected virtual void EnsureValidState() { }

        // --- Snapshotting ---

        /// <summary>
        /// Restores the aggregate's state from a snapshot.
        /// </summary>
        /// <param name="snapshot">The snapshot containing the state to restore.</param>
        public abstract void RestoreFromSnapshot(Snapshot? snapshot);

        /// <summary>
        /// Creates a snapshot of the aggregate's current state.
        /// </summary>
        /// <returns>A snapshot object containing the serialized state.</returns>
        public abstract Snapshot? CreateSnapshot();
    }
}
