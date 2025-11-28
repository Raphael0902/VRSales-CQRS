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
/// Represents a command to validate a reported loss, typically after an investigation.
/// </summary>
/// <param name="LossId">The unique identifier of the loss record to be validated.</param>
/// <param name="ValidatorId">The ID of the user who is validating the loss.</param>
/// <param name="Justification">A text field explaining the reason for the validation or any findings from the investigation.</param>
/// <remarks>
/// This command is part of a business process for managing losses. After a loss is reported,
/// it may require review and validation by a manager or auditor. This command captures that
/// action. The handler will update the status of the specified loss record.
/// </remarks>
public record ValidateLossCommand(
    Guid LossId,
    Guid ValidatorId,
    string Justification
) : IRequest;
