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

namespace StorIA.Core.Domain.Snapshots
{
    /// <summary>
    /// Represents the immutable state of an aggregate root at a specific version.
    /// </summary>
    /// <remarks>
    /// Snapshots are used in Event Sourcing to optimize the rehydration of aggregates
    /// by avoiding the need to replay the entire event stream.
    /// </remarks>
    public class Snapshot
    {
        /// <summary>
        /// Gets the unique identifier of the aggregate.
        /// </summary>
        public Guid AggregateId { get; }

        /// <summary>
        /// Gets the version number of the aggregate when this snapshot was taken.
        /// </summary>
        public int Version { get; }

        /// <summary>
        /// Gets the serialized state of the aggregate.
        /// </summary>
        /// <remarks>
        /// Typically a JSON string representing the aggregate's properties.
        /// </remarks>
        public string State { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Snapshot"/> class.
        /// </summary>
        /// <param name="aggregateId">The unique identifier of the aggregate.</param>
        /// <param name="version">The version of the aggregate at the time of the snapshot.</param>
        /// <param name="state">The serialized state of the aggregate.</param>
        public Snapshot(Guid aggregateId, int version, string state)
        {
            AggregateId = aggregateId;
            Version = version;
            State = state;
        }
    }
}
