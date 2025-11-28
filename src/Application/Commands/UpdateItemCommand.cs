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

using MediatR;

namespace StorIA.Core.Application.Commands
{
    /// <summary>
    /// Represents a command to update the properties of an existing inventory item.
    /// </summary>
    /// <remarks>
    /// This command is used to modify the core attributes of an item, such as its name,
    /// as well as any custom, dynamic attributes. The handler for this command will
    /// retrieve the item by its ID, apply the changes, and persist them.
    /// </remarks>
    public class UpdateItemCommand : IRequest
    {
        /// <summary>
        /// Gets or sets the unique identifier of the item to be updated.
        /// </summary>
        /// <value>The GUID of the target item.</value>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the new name for the item.
        /// </summary>
        /// <value>The updated item name.</value>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a dictionary of dynamic attributes for the item.
        /// </summary>
        /// <value>
        /// A dictionary containing key-value pairs of custom attributes. This allows for
        /// flexible, schema-less properties to be associated with an item.
        /// </value>
        public Dictionary<string, object> Attributes { get; set; } = new();
    }
}
