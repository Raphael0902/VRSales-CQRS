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

using StorIA.Core.Domain.Enums;

namespace StorIA.Core.Application.DTOs.ReadModels
{
    /// <summary>
    /// Represents a denormalized, read-optimized projection of a single stock movement.
    /// </summary>
    /// <remarks>
    /// This is a Read Model in a CQRS architecture, designed for efficiently querying the history
    /// of stock movements. It is populated by a projection that listens to stock-related domain events.
    ///
    /// The model is heavily denormalized, capturing point-in-time data like the item name, SKU, and user's full name.
    /// This is crucial for historical accuracy; even if the item's name or user's name changes later,
    /// this record will preserve the names as they were at the time of the movement. This design
    /// optimizes for read performance by eliminating the need for joins to other tables (like Users or Items)
    /// when retrieving movement history.
    /// </remarks>
    public class MovementReadModel
    {
        /// <summary>Gets or sets the unique identifier for the movement record.</summary>
        public Guid Id { get; set; }

        /// <summary>Gets or sets the ID of the item that was moved.</summary>
        public Guid ItemId { get; set; }

        /// <summary>Gets or sets the name of the item as it was at the time of movement.</summary>
        public string ItemName { get; set; } = string.Empty;

        /// <summary>Gets or sets the SKU of the item as it was at the time of movement.</summary>
        public string ItemSku { get; set; } = string.Empty;

        /// <summary>Gets or sets the ID of the user who performed the movement.</summary>
        public Guid UserId { get; set; }

        /// <summary>Gets or sets the full name of the user as it was at the time of movement.</summary>
        public string UserFullName { get; set; } = string.Empty;

        /// <summary>Gets or sets the type of movement (e.g., Entry, Checkout).</summary>
        public MovementType Type { get; set; }

        /// <summary>Gets or sets the quantity of items moved. This is positive for entries and typically positive for checkouts as well.</summary>
        public int Quantity { get; set; }

        /// <summary>Gets or sets the date and time when the movement occurred.</summary>
        public DateTime MovementDate { get; set; }

        /// <summary>Gets or sets any optional observations or notes about the transaction.</summary>
        public string Observations { get; set; } = string.Empty;

        /// <summary>Gets or sets the tenant identifier for multi-tenant data isolation.</summary>
        public Guid TenantId { get; set; }
    }
}
