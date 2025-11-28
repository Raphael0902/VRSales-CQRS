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
using MediatR;

namespace StorIA.Core.Application.Features.Losses.Commands;

/// <summary>
/// Represents a command to report a new financial or inventory loss.
/// </summary>
/// <param name="TenantId">The ID of the tenant reporting the loss.</param>
/// <param name="Description">A description of the loss event.</param>
/// <param name="Amount">The monetary value of the loss.</param>
/// <param name="DateOfLoss">The date the loss occurred.</param>
/// <param name="ReportedBy">The ID of the user reporting the loss.</param>
/// <remarks>
/// This command is used to initiate the process of recording a loss. The handler for this command
/// will create a new loss record, persist it, and may trigger notifications or other workflows.
/// It returns the unique identifier of the newly created loss record.
/// </remarks>
public record ReportLossCommand(
    Guid TenantId,
    string Description,
    decimal Amount,
    DateTime DateOfLoss,
    Guid ReportedBy
) : IRequest<Guid>;
