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

namespace StorIA.Core.Application.Features.Losses.Handlers;

/// <summary>
/// Handles the <see cref="ReportLossCommand"/> to create and persist a new loss record.
/// </summary>
/// <remarks>
/// This handler orchestrates the business logic for reporting a loss. It uses a factory method
/// on the <see cref="Loss"/> aggregate root to create a new instance, ensuring that all
/// business invariants for creation are met. It then persists the new aggregate to the database.
/// </remarks>
public class ReportLossCommandHandler : IRequestHandler<ReportLossCommand, Guid>
{
    private readonly IAggregateRepository<Loss> _lossRepository;

    /// <summary>
    /// Initializes a new instance of the <see cref="ReportLossCommandHandler"/> class.
    /// </summary>
    /// <param name="lossRepository">The repository for accessing and persisting Loss aggregates.</param>
    public ReportLossCommandHandler(IAggregateRepository<Loss> lossRepository)
    {
        _lossRepository = lossRepository;
    }

    /// <summary>
    /// Handles the command to report a new loss.
    /// </summary>
    /// <param name="request">The command containing the details of the loss to report.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>
    /// A task that represents the asynchronous operation. The task result contains the
    /// unique identifier of the newly created loss record.
    /// </returns>
    public async Task<Guid> Handle(ReportLossCommand request, CancellationToken cancellationToken)
    {
        // Use the domain entity's factory method to create the new Loss aggregate.
        // This encapsulates the creation logic and ensures the object is always in a valid state.
        var loss = Loss.Report(
            request.TenantId,
            request.Description,
            request.Amount,
            request.DateOfLoss,
            request.ReportedBy
        );

        // Persist the new aggregate to the database.
        await _lossRepository.SaveAsync(loss);

        // Return the ID of the newly created entity.
        return loss.Id;
    }
}
