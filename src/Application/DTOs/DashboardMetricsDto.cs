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
    /// Represents a Data Transfer Object for real-time dashboard metrics.
    /// </summary>
    /// <remarks>
    /// This DTO is designed to provide a quick, summarized snapshot of key performance indicators (KPIs)
    /// for a dashboard view, focusing on the current day's activity.
    /// </remarks>
    public class DashboardMetricsDto
    {
        /// <summary>
        /// Gets or sets the total monetary value of all sales that occurred today.
        /// </summary>
        public decimal TotalSalesToday { get; set; }

        /// <summary>
        /// Gets or sets the total count of unique orders placed today.
        /// </summary>
        public long UniqueOrdersToday { get; set; }
    }
}
