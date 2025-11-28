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
/// Represents the result of an accounts payable aging analysis.
/// </summary>
public class PayablesAgingDto
{
    /// <summary>
    /// Gets or sets the collection of aging buckets.
    /// </summary>
    /// <value>
    /// A collection of <see cref="AgingBucketDto"/>, each representing a time interval (e.g., 0-30 days, 31-60 days).
    /// </value>
    public IEnumerable<AgingBucketDto> Buckets { get; set; } = new List<AgingBucketDto>();
}

/// <summary>
/// Represents a specific time bucket in an aging report.
/// </summary>
public class AgingBucketDto
{
    /// <summary>
    /// Gets or sets the display name of the bucket (e.g., "0-30 Days").
    /// </summary>
    /// <value>
    /// A non-null string describing the time range.
    /// </value>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the total amount pending in this bucket.
    /// </summary>
    /// <value>
    /// A decimal value representing the total payables for this timeframe.
    /// </value>
    public decimal TotalAmount { get; set; }
}
