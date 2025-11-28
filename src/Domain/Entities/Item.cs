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
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using StorIA.Core.Domain.Events;
using StorIA.Core.Domain.Snapshots;

namespace StorIA.Core.Domain.Entities
{
    /// <summary>
    /// Represents a product or material managed in inventory.
    /// </summary>
    /// <remarks>
    /// Aggregate Root for inventory management. Tracks stock levels, movements, and master data.
    /// </remarks>
    public class Item : AggregateRoot
    {
        /// <summary>
        /// Identifier of the tenant owning this item master.
        /// </summary>
        public Guid TenantId { get; private set; }

        /// <summary>
        /// The descriptive name of the item.
        /// </summary>
        public string Name { get; private set; }

        /// <summary>
        /// Stock Keeping Unit code. Must be unique within the tenant.
        /// </summary>
        public string Sku { get; private set; }

        /// <summary>
        /// Current quantity available in stock.
        /// </summary>
        /// <remarks>
        /// Updated strictly through domain events to ensure consistency.
        /// </remarks>
        public int Quantity { get; private set; }

        /// <summary>
        /// Creation timestamp.
        /// </summary>
        public DateTime CreatedAt { get; private set; }

        /// <summary>
        /// Last update timestamp.
        /// </summary>
        public DateTime? UpdatedAt { get; private set; }

        /// <summary>
        /// Indicates if the item is logically deleted.
        /// </summary>
        public bool IsDeleted { get; private set; }

        /// <summary>
        /// Collection of dynamic field values associated with this item.
        /// </summary>
        public virtual ICollection<FieldValue> FieldValues { get; private set; } = new List<FieldValue>();

        /// <summary>
        /// Required for ORM.
        /// </summary>
        public Item()
        {
            Name = null!;
            Sku = null!;
        }

        /// <summary>
        /// Factory constructor to create a new inventory item.
        /// </summary>
        /// <param name="id">Unique identifier.</param>
        /// <param name="tenantId">The tenant scope.</param>
        /// <param name="name">Item name.</param>
        /// <param name="sku">Unique SKU.</param>
        /// <param name="initialQuantity">Starting stock.</param>
        public Item(Guid id, Guid tenantId, string name, string sku, int initialQuantity) : this()
        {
            if (id == Guid.Empty) throw new ArgumentException("Item ID must be provided.", nameof(id));
            if (tenantId == Guid.Empty) throw new ArgumentException("Tenant ID must be provided.", nameof(tenantId));
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Item name cannot be empty.", nameof(name));
            if (string.IsNullOrWhiteSpace(sku)) throw new ArgumentException("Item SKU cannot be empty.", nameof(sku));
            if (initialQuantity < 0) throw new ArgumentException("Initial quantity cannot be negative.", nameof(initialQuantity));

            ApplyChange(new ItemCreatedEvent(id, tenantId, name, sku, initialQuantity));
        }

        /// <summary>
        /// Increases the stock level.
        /// </summary>
        /// <param name="quantity">Amount to add (must be positive).</param>
        /// <param name="userId">User performing the action.</param>
        /// <param name="observations">Reason for increase.</param>
        public void IncreaseStock(int quantity, Guid userId, string observations)
        {
            if (quantity <= 0) throw new ArgumentException("Amount to increase must be positive.", nameof(quantity));
            ApplyChange(new StockIncreasedEvent(Id, quantity, userId, TenantId, observations));
        }

        /// <summary>
        /// Decreases the stock level.
        /// </summary>
        /// <param name="quantity">Amount to remove (must be positive).</param>
        /// <param name="userId">User performing the action.</param>
        /// <param name="observations">Reason for decrease.</param>
        /// <exception cref="InvalidOperationException">Thrown if insufficient stock.</exception>
        public void DecreaseStock(int quantity, Guid userId, string observations)
        {
            if (quantity <= 0) throw new ArgumentException("Amount to decrease must be positive.", nameof(quantity));
            if (Quantity < quantity) throw new InvalidOperationException("Insufficient stock to perform the operation.");

            const int LowStockThreshold = 20;
            if (Quantity >= LowStockThreshold && (Quantity - quantity) < LowStockThreshold)
            {
                ApplyChange(new ItemStockBelowThresholdEvent(Id, Quantity - quantity));
            }

            ApplyChange(new StockDecreasedEvent(Id, quantity, userId, TenantId, observations));
        }

        /// <summary>
        /// Updates the item's name.
        /// </summary>
        public void UpdateName(string newName)
        {
            if (string.IsNullOrWhiteSpace(newName) || newName.Equals(Name, StringComparison.Ordinal))
            {
                return;
            }
            ApplyChange(new ItemNameUpdatedEvent(Id, newName));
        }

        /// <summary>
        /// Updates a dynamic field value.
        /// </summary>
        public void UpdateFieldValue(FieldValue fieldValue, FieldDefinition fieldDef, object? newValue)
        {
            var newValueAsString = newValue?.ToString();
            if (fieldValue.Value.Equals(newValueAsString, StringComparison.Ordinal))
            {
                return;
            }

            ApplyChange(new FieldValueUpdatedEvent(Id, fieldValue.Id, fieldDef.Name, newValueAsString ?? string.Empty));
        }

        /// <summary>
        /// Marks the item as deleted.
        /// </summary>
        public void Delete()
        {
            if (IsDeleted)
            {
                return;
            }
            ApplyChange(new ItemDeletedEvent(Id));
        }

        /// <inheritdoc />
        protected override void When(IDomainEvent @event)
        {
            switch (@event)
            {
                case ItemCreatedEvent e:
                    Id = e.AggregateId;
                    TenantId = e.TenantId;
                    Name = e.Name;
                    Sku = e.Sku;
                    Quantity = e.InitialQuantity;
                    CreatedAt = e.OccurredOn;
                    break;

                case StockIncreasedEvent e:
                    Quantity += e.Quantity;
                    UpdatedAt = e.OccurredOn;
                    break;

                case StockDecreasedEvent e:
                    Quantity -= e.Quantity;
                    UpdatedAt = e.OccurredOn;
                    break;

                case ItemNameUpdatedEvent e:
                    Name = e.NewName;
                    UpdatedAt = e.OccurredOn;
                    break;

                case ItemStockBelowThresholdEvent:
                    break;

                case FieldValueUpdatedEvent e:
                    var fieldValue = FieldValues.FirstOrDefault(fv => fv.Id == e.FieldValueId);
                    if (fieldValue != null)
                    {
                        fieldValue.UpdateValue(e.Value?.ToString() ?? string.Empty);
                        UpdatedAt = e.OccurredOn;
                    }
                    break;

                case ItemDeletedEvent e:
                    IsDeleted = true;
                    UpdatedAt = e.OccurredOn;
                    break;
            }
        }

        #region Snapshotting

        private class ItemSnapshotState
        {
            public Guid TenantId { get; set; }
            public string Name { get; set; } = string.Empty;
            public string Sku { get; set; } = string.Empty;
            public int Quantity { get; set; }
            public DateTime CreatedAt { get; set; }
            public DateTime? UpdatedAt { get; set; }
            public bool IsDeleted { get; set; }
        }

        /// <inheritdoc />
        public override Snapshot? CreateSnapshot()
        {
            var state = new ItemSnapshotState
            {
                TenantId = this.TenantId,
                Name = this.Name,
                Sku = this.Sku,
                Quantity = this.Quantity,
                CreatedAt = this.CreatedAt,
                UpdatedAt = this.UpdatedAt,
                IsDeleted = this.IsDeleted
            };
            var data = JsonSerializer.Serialize(state);
            return new Snapshot(this.Id, this.Version, data);
        }

        /// <inheritdoc />
        public override void RestoreFromSnapshot(Snapshot? snapshot)
        {
            if (snapshot is null) return;
            var state = JsonSerializer.Deserialize<ItemSnapshotState>(snapshot.State);
            if (state != null)
            {
                this.TenantId = state.TenantId;
                this.Name = state.Name ?? string.Empty;
                this.Sku = state.Sku ?? string.Empty;
                this.Quantity = state.Quantity;
                this.CreatedAt = state.CreatedAt;
                this.UpdatedAt = state.UpdatedAt;
                this.IsDeleted = state.IsDeleted;
                this.Version = snapshot.Version;
            }
        }
        #endregion
    }
}
