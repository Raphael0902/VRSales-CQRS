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

namespace StorIA.Core.Domain.Entities
{
    /// <summary>
    /// Stores a materialized view of an aggregate at a specific point in time.
    /// </summary>
    /// <remarks>
    /// Used by the Event Sourcing mechanism to optimize loading times by avoiding full replay of long event streams.
    /// </remarks>
    public class SnapshotData
    {
        /// <summary>
        /// Unique identifier of the snapshot record.
        /// </summary>
        public Guid Id { get; private set; }

        /// <summary>
        /// The identifier of the aggregate this snapshot belongs to.
        /// </summary>
        public Guid AggregateId { get; private set; }

        /// <summary>
        /// The version of the aggregate captured in this snapshot.
        /// </summary>
        public int Version { get; private set; }

        /// <summary>
        /// The type name of the aggregate (e.g., "Item", "Invoice").
        /// </summary>
        public string AggregateType { get; private set; }

        /// <summary>
        /// JSON-serialized state of the aggregate.
        /// </summary>
        public string Data { get; private set; }

        /// <summary>
        /// UTC timestamp when the snapshot was taken.
        /// </summary>
        public DateTime Timestamp { get; private set; }

        /// <summary>
        /// Private constructor for ORM.
        /// </summary>
        private SnapshotData()
        {
            AggregateType = string.Empty;
            Data = string.Empty;
        }

        /// <summary>
        /// Creates a new snapshot record.
        /// </summary>
        public SnapshotData(Guid aggregateId, int version, Type aggregateType, string data)
        {
            Id = Guid.NewGuid();
            AggregateId = aggregateId;
            Version = version;
            AggregateType = aggregateType.Name;
            Data = data;
            Timestamp = DateTime.UtcNow;
        }
    }
}
