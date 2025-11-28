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
    /// Represents a domain event that has been moved to cold storage (archive).
    /// </summary>
    /// <remarks>
    /// This entity mirrors the structure of <see cref="StoredEvent"/> but is stored in a separate
    /// archival store (e.g., Azure Blob Storage, Cold SQL Table) to reduce the size of the active event store.
    /// </remarks>
    public class ArchivedEvent
    {
        /// <summary>
        /// Gets the unique identifier of the event.
        /// </summary>
        public Guid Id { get; private set; }

        /// <summary>
        /// Gets the identifier of the aggregate root.
        /// </summary>
        public Guid AggregateId { get; private set; }

        /// <summary>
        /// Gets the type of the event.
        /// </summary>
        public string EventType { get; private set; } = null!;

        /// <summary>
        /// Gets the UTC timestamp when the event occurred.
        /// </summary>
        public DateTime Timestamp { get; private set; }

        /// <summary>
        /// Gets the identifier of the user responsible for the event.
        /// </summary>
        public Guid UserId { get; private set; }

        /// <summary>
        /// Gets the version of the aggregate at the time of the event.
        /// </summary>
        public int Version { get; private set; }

        /// <summary>
        /// Gets the schema version of the event payload.
        /// </summary>
        public int EventVersion { get; private set; }

        /// <summary>
        /// Gets the serialized event data.
        /// </summary>
        public string Data { get; private set; } = null!;

        /// <summary>
        /// Private constructor for serialization support.
        /// </summary>
        private ArchivedEvent() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="ArchivedEvent"/> class from a <see cref="StoredEvent"/>.
        /// </summary>
        /// <param name="storedEvent">The stored event to archive.</param>
        public ArchivedEvent(StoredEvent storedEvent)
        {
            Id = storedEvent.Id;
            AggregateId = storedEvent.AggregateId;
            EventType = storedEvent.EventType;
            Timestamp = storedEvent.Timestamp;
            UserId = storedEvent.UserId;
            Version = storedEvent.Version;
            EventVersion = storedEvent.EventVersion;
            Data = storedEvent.Data;
        }
    }
}
