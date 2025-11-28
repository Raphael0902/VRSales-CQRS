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

namespace Storia.Analytics.Processor.Models;

/// <summary>
/// Represents a fact record for inventory or financial losses.
/// Used for risk management and operational efficiency analysis.
/// </summary>
public class FactLoss
{
    /// <summary>
    /// Gets or sets the unique identifier for the loss event.
    /// </summary>
    public Guid LossId { get; set; }

    /// <summary>
    /// Gets or sets the tenant identifier for data isolation.
    /// </summary>
    public Guid TenantId { get; set; }

    /// <summary>
    /// Gets or sets a descriptive reason for the loss (e.g., "Theft", "Spoilage", "Damage").
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the monetary value of the loss.
    /// </summary>
    public decimal Amount { get; set; }

    /// <summary>
    /// Gets or sets the date when the loss was recorded in the system.
    /// </summary>
    public DateTime DateOfLoss { get; set; }

    /// <summary>
    /// Gets or sets the user ID of the person who reported the loss.
    /// </summary>
    public Guid ReportedBy { get; set; }

    /// <summary>
    /// Gets or sets the timestamp when the loss actually occurred (business time).
    /// </summary>
    public DateTime OccurredOn { get; set; }
}
