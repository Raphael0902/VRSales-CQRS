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
    /// Represents the request body for updating an existing inventory item.
    /// </summary>
    /// <remarks>
    /// This DTO is used to modify the descriptive properties of an item, such as its name and
    /// custom attributes. Critical properties like SKU and stock quantity are intentionally omitted.
    /// SKU is treated as an immutable identifier after creation. Stock quantity must only be
    /// altered via explicit stock movement commands (e.g., IncreaseStock, DecreaseStock) to
    /// ensure a complete and traceable audit trail.
    /// </remarks>
    public class UpdateItemRequestDto
    {
        /// <summary>
        /// Gets or sets the new name for the item.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a dictionary containing the custom attributes to be updated.
        /// The key is the attribute name, and the value is the new attribute value.
        /// </summary>
        public Dictionary<string, object> Attributes { get; set; } = new Dictionary<string, object>();
    }
}
