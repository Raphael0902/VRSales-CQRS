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

namespace StorIA.Storia.Analytics.Api.Models;

/// <summary>
/// Encapsulates a high-level summary of financial or inventory losses.
/// </summary>
public class LossSummaryDto
{
    /// <summary>
    /// Gets or sets the total count of loss events recorded.
    /// </summary>
    /// <value>
    /// A non-negative integer representing the frequency of losses.
    /// </value>
    public int TotalLosses { get; set; }

    /// <summary>
    /// Gets or sets the total monetary value of the losses.
    /// </summary>
    /// <value>
    /// A decimal value representing the financial impact.
    /// </value>
    public decimal TotalAmount { get; set; }
}
