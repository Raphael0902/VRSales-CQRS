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

namespace StorIA.Core.Application.DTOs
{
    /// <summary>
    /// Represents a Data Transfer Object for an inventory item.
    /// </summary>
    /// <remarks>
    /// This DTO provides a client-friendly representation of an item, often populated from a
    /// denormalized <see cref="ReadModels.ItemReadModel"/>. It includes both core properties
    /// and a flexible dictionary for custom attributes.
    /// </remarks>
    public class ItemDto
    {
        /// <summary>Gets or sets the unique identifier for the item.</summary>
        public Guid Id { get; set; }

        /// <summary>Gets or sets the name of the item (e.g., "Safety Helmet").</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>Gets or sets the SKU (Stock Keeping Unit), a unique code for the item.</summary>
        public string Sku { get; set; } = string.Empty;

        /// <summary>Gets or sets the current calculated quantity of the item in stock.</summary>
        public int StockQuantity { get; set; }

        /// <summary>Gets or sets the date and time when the item was created.</summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>Gets or sets the date and time of the last update to the item.</summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Gets or sets a dictionary of custom, dynamic attributes for the item.
        /// The key is the attribute name, and the value is the attribute's value.
        /// </summary>
        public Dictionary<string, object> Attributes { get; set; } = new Dictionary<string, object>();
    }
}
