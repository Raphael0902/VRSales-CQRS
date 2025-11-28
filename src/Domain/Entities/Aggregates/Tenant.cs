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
using System.Text.Json;
using StorIA.Core.Domain.Entities;
using StorIA.Core.Domain.Events;
using StorIA.Core.Domain.Events.Tenant;
using StorIA.Core.Domain.Snapshots;

namespace StorIA.Core.Domain.Entities.Aggregates
{
    /// <summary>
    /// Represents a customer or organization isolation boundary within the system.
    /// </summary>
    /// <remarks>
    /// Aggregate Root for tenant management. Handles data residency settings.
    /// </remarks>
    public class Tenant : AggregateRoot
    {
        /// <summary>
        /// The display name of the tenant.
        /// </summary>
        public string Name { get; private set; } = null!;

        /// <summary>
        /// Indicates if the tenant is enabled.
        /// </summary>
        public bool IsActive { get; private set; }

        /// <summary>
        /// The geographical region where the tenant's data must reside.
        /// </summary>
        public string HomeRegion { get; private set; } = null!;

        /// <summary>
        /// Required for reconstruction.
        /// </summary>
        public Tenant() { }

        /// <summary>
        /// Creates a new tenant.
        /// </summary>
        /// <param name="name">Tenant name.</param>
        /// <param name="homeRegion">Data residency region.</param>
        /// <returns>New <see cref="Tenant"/> aggregate.</returns>
        public static Tenant Create(string name, string homeRegion)
        {
            var tenant = new Tenant();
            tenant.ApplyChange(new TenantCreatedEvent(Guid.NewGuid(), name, homeRegion));
            return tenant;
        }

        /// <summary>
        /// Assigns or updates the home region.
        /// </summary>
        public void AssignHomeRegion(string homeRegion)
        {
            ApplyChange(new TenantHomeRegionAssignedEvent(Id, homeRegion));
        }

        /// <inheritdoc />
        protected override void When(IDomainEvent @event)
        {
            switch (@event)
            {
                case TenantCreatedEvent e:
                    Id = e.AggregateId;
                    Name = e.Name;
                    IsActive = true;
                    HomeRegion = e.HomeRegion;
                    break;
                case TenantHomeRegionAssignedEvent e:
                    HomeRegion = e.HomeRegion;
                    break;
            }
        }

        /// <inheritdoc />
        public override Snapshot? CreateSnapshot()
        {
            var state = JsonSerializer.Serialize(new { Name, IsActive, HomeRegion });
            return new TenantSnapshot(Id, Version, state);
        }

        /// <inheritdoc />
        public override void RestoreFromSnapshot(Snapshot? snapshot)
        {
            if (snapshot is not TenantSnapshot tenantSnapshot)
                return;

            var state = JsonSerializer.Deserialize<JsonElement>(tenantSnapshot.State);
            Name = state.GetProperty("Name").GetString() ?? string.Empty;
            IsActive = state.GetProperty("IsActive").GetBoolean();
            HomeRegion = state.GetProperty("HomeRegion").GetString() ?? string.Empty;
            Version = tenantSnapshot.Version;
        }
    }
}
