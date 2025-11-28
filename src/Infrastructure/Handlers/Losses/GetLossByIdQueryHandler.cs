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
using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Features.Losses.Queries;
using StorIA.Core.Application.Interfaces.Repositories;
using StorIA.Core.Domain.ReadModels;

namespace StorIA.Infrastructure.Handlers.Losses;

/// <summary>
/// Retrieves a specific loss report by its unique identifier.
/// </summary>
public class GetLossByIdQueryHandler : IRequestHandler<GetLossByIdQuery, LossDto?>
{
    private readonly IReadModelRepository<LossReadModel> _readModelRepository;

    /// <summary>
    /// Creates a handler bound to the Loss Read Model repository.
    /// </summary>
    public GetLossByIdQueryHandler(IReadModelRepository<LossReadModel> readModelRepository)
    {
        _readModelRepository = readModelRepository;
    }

    /// <inheritdoc />
    /// <returns>The Loss DTO if found; otherwise, null.</returns>
    public async Task<LossDto?> Handle(GetLossByIdQuery request, CancellationToken cancellationToken)
    {
        var lossReadModel = await _readModelRepository.GetByIdAsync(request.Id);

        if (lossReadModel == null)
        {
            return null;
        }

        return new LossDto
        {
            Id = lossReadModel.Id,
            TenantId = lossReadModel.TenantId,
            Description = lossReadModel.Description,
            Amount = lossReadModel.Amount,
            DateOfLoss = lossReadModel.DateOfLoss,
            ReportedBy = lossReadModel.ReportedBy,
            Status = lossReadModel.Status.ToString()
        };
    }
}
