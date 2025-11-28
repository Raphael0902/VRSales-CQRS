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

namespace StorIA.Core.Application.DTOs
{
    /// <summary>
    /// Represents a Data Transfer Object for a historical stock movement.
    /// </summary>
    /// <remarks>
    /// This DTO is a client-friendly representation of a <see cref="ReadModels.MovementReadModel"/>.
    /// It provides a denormalized view of a single stock transaction, including point-in-time
    /// details about the item and the user involved, making it ideal for displaying movement history.
    /// </remarks>
    public class MovementDto
    {
        /// <summary>Gets or sets the unique identifier for the movement.</summary>
        public Guid Id { get; set; }

        /// <summary>Gets or sets the ID of the item that was moved.</summary>
        public Guid ItemId { get; set; }

        /// <summary>Gets or sets the name of the item at the time of the movement.</summary>
        public string ItemName { get; set; } = string.Empty;

        /// <summary>Gets or sets the SKU of the item at the time of the movement.</summary>
        public string ItemSku { get; set; } = string.Empty;

        /// <summary>Gets or sets the ID of the user who performed the movement.</summary>
        public Guid UserId { get; set; }

        /// <summary>Gets or sets the full name of the user who performed the movement.</summary>
        public string UserFullName { get; set; } = string.Empty;

        /// <summary>Gets or sets the type of movement (e.g., "Entry", "Checkout").</summary>
        public string Type { get; set; } = string.Empty;

        /// <summary>Gets or sets the quantity of items moved.</summary>
        public int Quantity { get; set; }

        /// <summary>Gets or sets the date and time when the movement occurred.</summary>
        public DateTime MovementDate { get; set; }

        /// <summary>Gets or sets optional observations or notes about the movement.</summary>
        public string? Observations { get; set; }
    }
}
