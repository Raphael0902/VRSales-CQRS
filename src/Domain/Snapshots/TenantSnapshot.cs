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
namespace StorIA.Core.Domain.Snapshots
{
    /// <summary>
    /// Represents a point-in-time snapshot of a <see cref="StorIA.Core.Domain.Entities.Aggregates.Tenant"/> aggregate.
    /// </summary>
    public class TenantSnapshot : Snapshot
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TenantSnapshot"/> class.
        /// </summary>
        /// <param name="aggregateId">The unique identifier of the tenant.</param>
        /// <param name="version">The version of the tenant aggregate.</param>
        /// <param name="state">The serialized state of the tenant.</param>
        public TenantSnapshot(Guid aggregateId, int version, string state)
            : base(aggregateId, version, state)
        {
        }
    }
}
