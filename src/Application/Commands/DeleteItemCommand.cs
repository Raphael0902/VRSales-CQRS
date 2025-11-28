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
    /// Represents a command to delete an item from the inventory.
    /// </summary>
    /// <remarks>
    /// This command encapsulates the request to remove an item. The handler for this command
    /// will locate the item by its ID and permanently delete it. Business logic, such as
    /// checking for existing stock or open orders, should be handled within the command handler
    /// before deletion.
    /// </remarks>
    public class DeleteItemCommand : IRequest
    {
        /// <summary>
        /// Gets or sets the unique identifier of the item to be deleted.
        /// </summary>
        /// <value>The GUID of the target item.</value>
        public Guid Id { get; set; }
    }
}
