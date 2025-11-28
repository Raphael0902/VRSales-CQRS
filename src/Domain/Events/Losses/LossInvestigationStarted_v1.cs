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
using StorIA.Core.Domain.Attributes;
using StorIA.Core.Domain.Events;

namespace StorIA.Core.Domain.Events.Losses;

/// <summary>
/// Event raised when an investigation into a reported loss is started.
/// </summary>
/// <param name="AggregateId">The unique identifier of the loss report.</param>
/// <param name="InvestigatorId">The identifier of the user assigned to investigate.</param>
/// <param name="InvestigationStartDate">The date the investigation began.</param>
/// <param name="InitialNotes">Initial observations or notes.</param>
[EventVersion(1)]
public record LossInvestigationStarted_v1(
    Guid AggregateId,
    Guid InvestigatorId,
    DateTime InvestigationStartDate,
    string InitialNotes
) : DomainEventBase(AggregateId);
