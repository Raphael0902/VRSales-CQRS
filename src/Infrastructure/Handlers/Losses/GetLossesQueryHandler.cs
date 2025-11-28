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

using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Features.Losses.Queries;
using StorIA.Core.Application.Interfaces.Repositories;
using StorIA.Core.Domain.ReadModels;

namespace StorIA.Infrastructure.Handlers.Losses;

/// <summary>
/// Handles the retrieval of a paged list of loss reports.
/// </summary>
public class GetLossesQueryHandler : IRequestHandler<GetLossesQuery, PagedResult<LossDto>>
{
    private readonly IReadModelRepository<LossReadModel> _readModelRepository;

    /// <summary>
    /// Creates a handler bound to the Loss Read Model repository.
    /// </summary>
    public GetLossesQueryHandler(IReadModelRepository<LossReadModel> readModelRepository)
    {
        _readModelRepository = readModelRepository;
    }

    /// <inheritdoc />
    /// <returns>A paged result containing Loss DTOs.</returns>
    public async Task<PagedResult<LossDto>> Handle(GetLossesQuery request, CancellationToken cancellationToken)
    {
        var pagedResult = await _readModelRepository.GetAllPagedAsync(request.PageNumber, request.PageSize);
        var lossDtos = pagedResult.Items.Select(loss => new LossDto
        {
            Id = loss.Id,
            TenantId = loss.TenantId,
            Description = loss.Description,
            Amount = loss.Amount,
            DateOfLoss = loss.DateOfLoss,
            ReportedBy = loss.ReportedBy,
            Status = loss.Status.ToString()
        });

        return new PagedResult<LossDto>(lossDtos, pagedResult.TotalCount, request.PageNumber, request.PageSize);
    }
}
