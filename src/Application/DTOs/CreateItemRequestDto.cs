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
using System.Collections.Generic;

namespace StorIA.Core.Application.DTOs
{
    /// <summary>
    /// Represents the request body for creating a new inventory item.
    /// </summary>
    /// <remarks>
    /// This DTO is used in the API endpoint for item creation. It contains all the necessary
    /// information to define a new item, including its name, SKU, initial stock level, and
    /// any custom, dynamic attributes.
    /// </remarks>
    public class CreateItemRequestDto
    {
        /// <summary>
        /// Gets or sets the name of the item.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the Stock Keeping Unit (SKU), which must be unique.
        /// </summary>
        public string Sku { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the initial quantity of the item in stock.
        /// </summary>
        public int StockQuantity { get; set; }

        /// <summary>
        /// Gets or sets a dictionary of custom, dynamic attributes for the item.
        /// The key is the attribute name (e.g., "Color", "Size"), and the value is the attribute's value.
        /// </summary>
        public Dictionary<string, object> Attributes { get; set; } = new Dictionary<string, object>();
    }
}
