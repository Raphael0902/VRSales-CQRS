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

namespace StorIA.Core.Application.Features.Losses.Handlers;

/// <summary>
/// Handles the <see cref="ValidateLossCommand"/> to update the status of a loss record.
/// </summary>
/// <remarks>
/// This handler is responsible for the business logic of validating a reported loss. It loads the
/// corresponding <see cref="Loss"/> aggregate, invokes the domain method to perform the validation,
/// and then persists the updated state.
/// </remarks>
public class ValidateLossCommandHandler : IRequestHandler<ValidateLossCommand>
{
    private readonly IAggregateRepository<Loss> _lossRepository;

    /// <summary>
    /// Initializes a new instance of the <see cref="ValidateLossCommandHandler"/> class.
    /// </summary>
    /// <param name="lossRepository">The repository for accessing and persisting Loss aggregates.</param>
    public ValidateLossCommandHandler(IAggregateRepository<Loss> lossRepository)
    {
        _lossRepository = lossRepository;
    }

    /// <summary>
    /// Handles the command to validate a loss.
    /// </summary>
    /// <param name="request">The command containing the details for the validation.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous handling operation.</returns>
    /// <exception cref="Core.Application.Common.Exceptions.NotFoundException">Thrown if the loss record with the specified ID is not found.</exception>
    public async Task Handle(ValidateLossCommand request, CancellationToken cancellationToken)
    {
        // Load the existing aggregate from the repository.
        var loss = await _lossRepository.GetByIdAsync(request.LossId);

        // Ensure the entity exists before attempting to modify it.
        if (loss == null)
        {
            // In a real implementation, a more specific exception should be thrown.
            throw new Common.Exceptions.NotFoundException(nameof(Loss), request.LossId);
        }

        // Call the domain method on the aggregate to perform the validation.
        // This keeps the business logic encapsulated within the domain model.
        loss.Validate(request.ValidatorId, request.Justification);

        // Persist the changes to the database.
        await _lossRepository.SaveAsync(loss);
    }
}
