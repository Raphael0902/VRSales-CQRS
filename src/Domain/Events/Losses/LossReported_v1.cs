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
using StorIA.Core.Domain.Attributes;
using StorIA.Core.Domain.Events;
using System;

namespace StorIA.Core.Domain.Events.Losses;

/// <summary>
/// Event raised when a new financial loss is reported.
/// </summary>
/// <param name="AggregateId">The unique identifier of the loss report.</param>
/// <param name="TenantId">The tenant identifier.</param>
/// <param name="Description">A description of the loss incident.</param>
/// <param name="Amount">The estimated financial value of the loss.</param>
/// <param name="DateOfLoss">The date when the loss occurred.</param>
/// <param name="ReportedBy">The identifier of the user reporting the loss.</param>
[EventVersion(1)]
public record LossReported_v1(
    Guid AggregateId,
    Guid TenantId,
    string Description,
    decimal Amount,
    DateTime DateOfLoss,
    Guid ReportedBy
) : DomainEventBase(AggregateId);
