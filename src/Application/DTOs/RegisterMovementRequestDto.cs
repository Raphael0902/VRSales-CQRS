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
    /// Represents the request body for registering a new stock movement.
    /// </summary>
    /// <remarks>
    /// This DTO is used by API endpoints that record a change in stock for a single item.
    /// The direction of the movement (increase or decrease) is typically determined by the
    /// specific endpoint being called.
    /// </remarks>
    public class RegisterMovementRequestDto
    {
        /// <summary>
        /// Gets or sets the unique identifier of the item being moved.
        /// </summary>
        public Guid ItemId { get; set; }

        /// <summary>
        /// Gets or sets the ID of the user (employee) performing the movement.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Gets or sets the quantity of item units being moved. This should be a positive integer.
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Gets or sets an optional field for observations or notes about the movement
        /// (e.g., "Returned with minor damage", "Withdrawn for Project X").
        /// </summary>
        public string? Observations { get; set; }
    }
}
