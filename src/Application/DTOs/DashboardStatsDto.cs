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
namespace StorIA.Core.Application.DTOs
{
    /// <summary>
    /// Represents a Data Transfer Object that encapsulates aggregated, high-level statistics for a dashboard.
    /// </summary>
    /// <remarks>
    /// This DTO provides a summary of key operational counts, such as the total number of items
    /// in inventory, active users, and recent activity. It is used to give a quick overview of the
    /// system's state on a dashboard.
    /// </remarks>
    public class DashboardStatsDto
    {
        /// <summary>
        /// Gets or sets the total count of distinct items registered in the inventory.
        /// </summary>
        public int TotalItemsCount { get; set; }

        /// <summary>
        /// Gets or sets the total number of currently active users in the system.
        /// </summary>
        public int ActiveUsersCount { get; set; }

        /// <summary>
        /// Gets or sets the total number of stock movements (e.g., entries, checkouts) recorded today.
        /// </summary>
        public int MovementsTodayCount { get; set; }
    }
}
