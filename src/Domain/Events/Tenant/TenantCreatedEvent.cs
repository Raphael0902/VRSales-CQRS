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
using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Domain.Events.Tenant
{
    /// <summary>
    /// Event raised when a new tenant is successfully created.
    /// </summary>
    /// <remarks>
    /// This event signifies the birth of a new tenant in the system.
    /// It carries essential metadata like the tenant's name and its data residency region.
    /// </remarks>
    /// <param name="AggregateId">The unique identifier of the newly created tenant.</param>
    /// <param name="Name">The display name of the tenant.</param>
    /// <param name="HomeRegion">The geographical region where the tenant's data resides.</param>
    public record TenantCreatedEvent(Guid AggregateId, string Name, string HomeRegion) : IDomainEvent
    {
        /// <summary>
        /// Gets the unique identifier of the event.
        /// </summary>
        public Guid EventId { get; } = Guid.NewGuid();

        /// <summary>
        /// Gets the UTC timestamp when the event occurred.
        /// </summary>
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
