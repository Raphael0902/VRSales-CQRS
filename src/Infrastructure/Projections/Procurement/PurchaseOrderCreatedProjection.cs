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
using StorIA.Core.Application.Interfaces.Repositories;
using StorIA.Core.Domain.Enums;
using StorIA.Core.Domain.Events.Procurement;
using StorIA.Core.Domain.ReadModels;
using StorIA.Infrastructure.Projections;

namespace StorIA.Infrastructure.Projections.Procurement;

public class PurchaseOrderCreatedProjection : IProjection<PurchaseOrderCreated_v1>
{
    private readonly IReadModelRepository<PurchaseOrderReadModel> _repository;

    public PurchaseOrderCreatedProjection(IReadModelRepository<PurchaseOrderReadModel> repository)
    {
        _repository = repository;
    }

    public async Task Handle(PurchaseOrderCreated_v1 @event)
    {
        var readModel = new PurchaseOrderReadModel
        {
            Id = @event.AggregateId,
            TenantId = @event.TenantId,
            SupplierId = @event.SupplierId,
            OrderDate = @event.OrderDate,
            Status = PurchaseOrderStatus.Draft,
            TotalAmount = @event.LineItems.Sum(li => li.TotalPrice),
            LineItems = @event.LineItems.Select(li => new PurchaseOrderLineItemReadModel(li.Id)
            {
                ItemId = li.ItemId,
                Description = li.Description,
                Quantity = li.Quantity,
                UnitPrice = li.UnitPrice,
                TotalPrice = li.TotalPrice,
                QuantityReceived = 0
            }).ToList()
        };

        await _repository.AddAsync(readModel);
    }
}
