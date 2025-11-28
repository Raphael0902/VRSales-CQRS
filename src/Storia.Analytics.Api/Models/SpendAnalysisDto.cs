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

namespace StorIA.Storia.Analytics.Api.Models;

/// <summary>
/// Represents a consolidated view of procurement spend analysis.
/// </summary>
public class SpendAnalysisDto
{
    /// <summary>
    /// Gets or sets the total spend across all categories.
    /// </summary>
    /// <value>
    /// The aggregate monetary value of all processed spend records.
    /// </value>
    public decimal TotalSpend { get; set; }

    /// <summary>
    /// Gets or sets the breakdown of spend by category.
    /// </summary>
    /// <value>
    /// A collection of <see cref="SpendByCategoryDto"/> items detailing spend per category.
    /// </value>
    public IEnumerable<SpendByCategoryDto> SpendByCategory { get; set; } = new List<SpendByCategoryDto>();
}

/// <summary>
/// Details the spend amount for a specific procurement category.
/// </summary>
public class SpendByCategoryDto
{
    /// <summary>
    /// Gets or sets the category name.
    /// </summary>
    /// <value>
    /// A unique identifier or name for the category (e.g., "IT Services", "Office Supplies").
    /// </value>
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the total amount spent in this category.
    /// </summary>
    /// <value>
    /// A decimal value representing the category's total spend.
    /// </value>
    public decimal TotalAmount { get; set; }
}
