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

using MediatR;

namespace StorIA.Core.Application.Commands
{
    /// <summary>
    /// Represents a command to create a new item in the inventory.
    /// </summary>
    /// <remarks>
    /// This command encapsulates the necessary data for creating a new item. A MediatR handler
    /// will process this command, creating a new 'Item' aggregate root, applying validation rules,
    /// and persisting it. The handler will return the unique identifier of the newly created item.
    /// </remarks>
    public class CreateItemCommand : IRequest<Guid>
    {
        /// <summary>
        /// Gets or sets the name of the item.
        /// </summary>
        /// <value>The item's name. Pre-condition: Cannot be null or empty.</value>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the Stock Keeping Unit (SKU) for the item.
        /// </summary>
        /// <value>The SKU, which should be unique across all items. Pre-condition: Cannot be null or empty.</value>
        public string Sku { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the initial stock quantity for the item.
        /// </summary>
        /// <value>The starting quantity. Pre-condition: Must be a non-negative integer.</value>
        public int InitialQuantity { get; set; }
    }
}
