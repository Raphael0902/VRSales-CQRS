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

namespace StorIA.Core.Application.DTOs;

/// <summary>
/// Represents a Data Transfer Object for recording a financial or inventory loss.
/// </summary>
/// <remarks>
/// This DTO is used to transfer information about a loss event, such as damaged goods, theft,
/// or other write-offs. It serves as a client-friendly representation of a loss record.
/// </remarks>
public class LossDto
{
    /// <summary>Gets or sets the unique identifier for the loss record.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the identifier of the tenant that owns this record.</summary>
    public Guid TenantId { get; set; }

    /// <summary>Gets or sets a description of the loss event.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the monetary value of the loss.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the date when the loss occurred.</summary>
    public DateTime DateOfLoss { get; set; }

    /// <summary>Gets or sets the ID of the user who reported the loss.</summary>
    public Guid ReportedBy { get; set; }

    /// <summary>Gets or sets the current status of the loss record (e.g., "Reported", "Resolved").</summary>
    public string Status { get; set; } = string.Empty;
}
