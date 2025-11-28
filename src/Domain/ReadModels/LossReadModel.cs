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

using System.ComponentModel.DataAnnotations.Schema;
using StorIA.Core.Domain.Enums;

namespace StorIA.Core.Domain.ReadModels;

/// <summary>
/// A denormalized read model representing a reported loss incident.
/// </summary>
public class LossReadModel
{
    /// <summary>
    /// Gets or sets the unique identifier of the loss report.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the tenant identifier.
    /// </summary>
    public Guid TenantId { get; set; }

    /// <summary>
    /// Gets or sets the UTC date and time when the loss was reported.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Gets or sets the UTC date and time when the loss record was last updated.
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the item that was lost or damaged.
    /// </summary>
    public Guid ItemId { get; set; }

    /// <summary>
    /// Gets or sets the name of the item.
    /// </summary>
    /// <remarks>Denormalized to avoid joins.</remarks>
    public string ItemName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the description of the loss.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the quantity lost.
    /// </summary>
    public decimal Quantity { get; set; }

    /// <summary>
    /// Gets or sets the monetary amount of the loss.
    /// </summary>
    [Column(TypeName = "decimal(18, 2)")]
    public decimal Amount { get; set; }

    /// <summary>
    /// Gets or sets the date of the loss.
    /// </summary>
    public DateTime DateOfLoss { get; set; }

    /// <summary>
    /// Gets or sets the reason provided for the loss (e.g., "Theft", "Damage").
    /// </summary>
    public string Reason { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the current status of the loss investigation.
    /// </summary>
    public LossStatus Status { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the user who reported the loss.
    /// </summary>
    public Guid ReportedBy { get; set; }
}
