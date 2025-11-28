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
namespace StorIA.Core.Domain.Events
{
    /// <summary>
    /// Represents the persistent form of a domain event as stored in the Event Store.
    /// </summary>
    /// <remarks>
    /// This is not a domain event itself, but a DTO used for persistence.
    /// It encapsulates the serialized event data and metadata.
    /// </remarks>
    public class StoredEvent
    {
        /// <summary>
        /// Gets the unique identifier of the stored event record.
        /// </summary>
        public Guid Id { get; private set; }

        /// <summary>
        /// Gets the identifier of the aggregate root associated with this event.
        /// </summary>
        public Guid AggregateId { get; private set; }

        /// <summary>
        /// Gets the fully qualified type name or alias of the event (e.g., "ItemCreatedEvent").
        /// </summary>
        public string EventType { get; private set; }

        /// <summary>
        /// Gets the UTC timestamp when the event was persisted.
        /// </summary>
        public DateTime Timestamp { get; private set; }

        /// <summary>
        /// Gets the identifier of the user who initiated the action that caused this event.
        /// </summary>
        public Guid UserId { get; private set; }

        /// <summary>
        /// Gets the version of the aggregate *after* this event is applied.
        /// </summary>
        /// <remarks>Used for optimistic concurrency control.</remarks>
        public int Version { get; private set; }

        /// <summary>
        /// Gets the schema version of the event payload.
        /// </summary>
        /// <remarks>Used for event upcasting.</remarks>
        public int EventVersion { get; private set; }

        /// <summary>
        /// Gets the serialized JSON payload of the event.
        /// </summary>
        public string Data { get; private set; }

        /// <summary>
        /// Private constructor for ORM materialization.
        /// </summary>
        private StoredEvent()
        {
            EventType = string.Empty;
            Data = string.Empty;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="StoredEvent"/> class.
        /// </summary>
        /// <param name="aggregateId">The aggregate identifier.</param>
        /// <param name="eventType">The event type discriminator.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="version">The aggregate version.</param>
        /// <param name="eventVersion">The event schema version.</param>
        /// <param name="data">The serialized event data.</param>
        public StoredEvent(Guid aggregateId, string eventType, Guid userId, int version, int eventVersion, string data)
        {
            Id = Guid.NewGuid();
            AggregateId = aggregateId;
            EventType = eventType;
            Timestamp = DateTime.UtcNow;
            UserId = userId;
            Version = version;
            EventVersion = eventVersion;
            Data = data;
        }
    }
}
