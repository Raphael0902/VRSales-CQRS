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
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using StorIA.Core.Application.Features.Losses.Commands;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;

namespace StorIA.Infrastructure.Handlers.Losses;

/// <summary>
/// Processes the initial reporting of a loss event (e.g., theft, damage).
/// </summary>
public class ReportLossCommandHandler : IRequestHandler<ReportLossCommand, Guid>
{
    private readonly IAggregateRepository<Loss> _eventStore;

    /// <summary>
    /// Creates a handler bound to the Loss aggregate repository.
    /// </summary>
    public ReportLossCommandHandler(IAggregateRepository<Loss> eventStore)
    {
        _eventStore = eventStore;
    }

    /// <inheritdoc />
    /// <remarks>
    /// <para>
    /// <b>Side Effects:</b>
    /// Creates a new Loss aggregate in 'Reported' status.
    /// </para>
    /// </remarks>
    /// <returns>The ID of the new Loss report.</returns>
    public async Task<Guid> Handle(ReportLossCommand request, CancellationToken cancellationToken)
    {
        // Factory method encapsulates validation logic (e.g., amount > 0).
        var loss = Loss.Report(
            request.TenantId,
            request.Description,
            request.Amount,
            request.DateOfLoss,
            request.ReportedBy
        );

        await _eventStore.SaveAsync(loss);

        return loss.Id;
    }
}
