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
using System.Threading.Tasks;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Application.Interfaces.Repositories;
using StorIA.Core.Domain.ReadModels;
using StorIA.Core.Domain.Enums;
using StorIA.Core.Domain.Events.Losses;

namespace StorIA.Infrastructure.Projections.Losses;

public class LossValidatedProjection : IProjection<LossValidated_v1>
{
    private readonly IReadModelRepository<LossReadModel> _readModelRepository;

    public LossValidatedProjection(IReadModelRepository<LossReadModel> readModelRepository)
    {
        _readModelRepository = readModelRepository;
    }

    public async Task Handle(LossValidated_v1 @event)
    {
        var readModel = await _readModelRepository.GetByIdAsync(@event.AggregateId);

        if (readModel != null)
        {
            readModel.Status = LossStatus.Validated;
            await _readModelRepository.UpdateAsync(readModel);
        }
    }
}
