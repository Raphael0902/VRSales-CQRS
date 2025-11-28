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
using System.ComponentModel.DataAnnotations.Schema;
using StorIA.Core.Domain.Events;

namespace StorIA.Core.Domain.Entities
{
    /// <summary>
    /// Abstract base class for all domain entities.
    /// </summary>
    /// <remarks>
    /// Provides a unique identifier and event management capabilities.
    /// Entities are defined by their identity (<see cref="Id"/>) rather than their attributes.
    /// </remarks>
    public abstract class BaseEntity
    {
        /// <summary>
        /// Gets the unique identifier for the entity.
        /// </summary>
        public Guid Id { get; protected set; }

        /// <summary>
        /// Internal list of domain events that have occurred on this entity but have not yet been committed.
        /// </summary>
        private readonly List<IDomainEvent> _domainEvents = new List<IDomainEvent>();

        /// <summary>
        /// Gets a read-only collection of uncommitted domain events raised by this entity.
        /// </summary>
        /// <remarks>
        /// These events are typically processed by a Unit of Work or Event Store upon persistence.
        /// Not mapped to the database schema.
        /// </remarks>
        [NotMapped]
        public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

        /// <summary>
        /// Adds a domain event to the entity's uncommitted event list.
        /// </summary>
        /// <param name="domainEvent">The domain event to add. Must not be null.</param>
        protected void AddDomainEvent(IDomainEvent domainEvent)
        {
            _domainEvents.Add(domainEvent);
        }

        /// <summary>
        /// Retrieves the list of uncommitted events.
        /// </summary>
        /// <returns>A read-only collection of events.</returns>
        public IReadOnlyCollection<IDomainEvent> GetUncommittedEvents()
        {
            return _domainEvents.AsReadOnly();
        }

        /// <summary>
        /// Clears all uncommitted domain events from the entity.
        /// </summary>
        /// <remarks>
        /// Call this method after the events have been successfully persisted or dispatched.
        /// </remarks>
        public void MarkEventsAsCommitted()
        {
            _domainEvents.Clear();
        }
    }
}
