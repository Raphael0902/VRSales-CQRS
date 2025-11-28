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

using System.Threading;
using System.Threading.Tasks;
using MediatR;
using StorIA.Core.Application.Features.Losses.Commands;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;

namespace StorIA.Infrastructure.Handlers.Losses;

/// <summary>
/// Handles the validation and approval/rejection of a reported loss.
/// </summary>
public class ValidateLossCommandHandler : IRequestHandler<ValidateLossCommand>
{
    private readonly IAggregateRepository<Loss> _eventStore;

    /// <summary>
    /// Creates a handler bound to the Loss aggregate repository.
    /// </summary>
    public ValidateLossCommandHandler(IAggregateRepository<Loss> eventStore)
    {
        _eventStore = eventStore;
    }

    /// <inheritdoc />
    /// <remarks>
    /// <para>
    /// <b>Workflow:</b>
    /// Updates the Loss aggregate status based on the validator's input.
    /// This is a state transition from 'Reported' to 'Validated' (or similar).
    /// </para>
    /// </remarks>
    public async Task Handle(ValidateLossCommand request, CancellationToken cancellationToken)
    {
        var loss = await _eventStore.GetByIdAsync(request.LossId);

        // Domain Logic: Applies validation rules and records the validator's decision.
        loss.Validate(request.ValidatorId, request.Justification);

        await _eventStore.SaveAsync(loss);
    }
}
