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
using StorIA.Core.Application.Interfaces.Repositories;
using StorIA.Core.Domain.Events.Procurement;
using StorIA.Core.Domain.ReadModels;
using StorIA.Infrastructure.Projections;

namespace StorIA.Infrastructure.Projections.Procurement;

public class SupplierCreatedProjection : IProjection<SupplierCreated_v1>
{
    private readonly IReadModelRepository<SupplierReadModel> _repository;

    public SupplierCreatedProjection(IReadModelRepository<SupplierReadModel> repository)
    {
        _repository = repository;
    }

    public async Task Handle(SupplierCreated_v1 @event)
    {
        var readModel = new SupplierReadModel
        {
            Id = @event.AggregateId,
            TenantId = @event.TenantId,
            Name = @event.Name,
            ContactEmail = @event.ContactEmail
        };

        await _repository.AddAsync(readModel);
    }
}
