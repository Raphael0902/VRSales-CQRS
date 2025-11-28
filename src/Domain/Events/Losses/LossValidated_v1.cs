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
/// Event raised when a reported loss has been validated and accepted.
/// </summary>
/// <param name="AggregateId">The unique identifier of the loss report.</param>
/// <param name="ValidatorId">The identifier of the user who validated the loss.</param>
/// <param name="ValidationDate">The date the loss was validated.</param>
/// <param name="Justification">The reason/justification for accepting the loss.</param>
[EventVersion(1)]
public record LossValidated_v1(
    Guid AggregateId,
    Guid ValidatorId,
    DateTime ValidationDate,
    string Justification
) : DomainEventBase(AggregateId);
