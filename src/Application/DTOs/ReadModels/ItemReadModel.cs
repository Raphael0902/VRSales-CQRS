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

namespace StorIA.Core.Application.DTOs.ReadModels
{
    /// <summary>
    /// Represents a denormalized, read-optimized projection of an inventory item.
    /// </summary>
    /// <remarks>
    /// This class is a Read Model in a CQRS architecture. It is specifically designed for efficient
    /// querying and display of item data. An <see cref="Interfaces.Projections.IProjection"/>
    /// is responsible for creating and updating instances of this model in a dedicated data store
    /// (e.g., a SQL table or a document in a NoSQL database) in response to domain events
    /// emitted by the 'Item' aggregate root.
    ///
    /// The model can be denormalized by including data from other related aggregates (e.g., category name)
    /// to avoid expensive joins at query time.
    /// </remarks>
    public class ItemReadModel
    {
        /// <summary>Gets or sets the unique identifier of the item, mirroring the aggregate root's ID.</summary>
        public Guid Id { get; set; }

        /// <summary>Gets or sets the ID of the tenant that owns this item.</summary>
        public Guid TenantId { get; set; }

        /// <summary>Gets or sets the name of the item.</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>Gets or sets the Stock Keeping Unit (SKU) of the item.</summary>
        public string Sku { get; set; } = string.Empty;

        /// <summary>Gets or sets the current calculated stock quantity for the item.</summary>
        public int StockQuantity { get; set; }

        /// <summary>Gets or sets the timestamp when the item was first created.</summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>Gets or sets the timestamp of the last update to this read model.</summary>
        public DateTime? UpdatedAt { get; set; }
    }
}
