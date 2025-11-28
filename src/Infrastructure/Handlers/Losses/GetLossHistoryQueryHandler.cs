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
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using StorIA.Core.Application.Features.Losses.Queries;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;
using StorIA.Core.Domain.Events;

namespace StorIA.Infrastructure.Handlers.Losses;

/// <summary>
/// Retrieves the complete audit trail (event history) for a Loss report.
/// </summary>
public class GetLossHistoryQueryHandler : IRequestHandler<GetLossHistoryQuery, IEnumerable<IDomainEvent>>
{
    private readonly IAggregateRepository<Loss> _lossRepository;

    /// <summary>
    /// Creates a handler bound to the Loss aggregate repository.
    /// </summary>
    public GetLossHistoryQueryHandler(IAggregateRepository<Loss> lossRepository)
    {
        _lossRepository = lossRepository;
    }

    /// <inheritdoc />
    /// <returns>A sequential list of domain events that have occurred for this Loss aggregate.</returns>
    public async Task<IEnumerable<IDomainEvent>> Handle(GetLossHistoryQuery request, CancellationToken cancellationToken)
    {
        // Direct access to Event Store stream
        var history = await _lossRepository.GetEventHistoryAsync(request.Id);
        return history;
    }
}
