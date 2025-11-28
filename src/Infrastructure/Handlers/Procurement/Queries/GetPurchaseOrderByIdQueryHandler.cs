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
using StorIA.Core.Application.Features.Procurement.Queries;
using StorIA.Core.Application.Interfaces.Repositories;
using StorIA.Core.Domain.ReadModels;

namespace StorIA.Infrastructure.Handlers.Procurement.Queries;

/// <summary>
/// Retrieves a Purchase Order by its ID from the Read Model.
/// </summary>
public class GetPurchaseOrderByIdQueryHandler : IRequestHandler<GetPurchaseOrderByIdQuery, PurchaseOrderDto?>
{
    private readonly IReadModelRepository<PurchaseOrderReadModel> _readModelRepository;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetPurchaseOrderByIdQueryHandler"/>.
    /// </summary>
    public GetPurchaseOrderByIdQueryHandler(IReadModelRepository<PurchaseOrderReadModel> readModelRepository)
    {
        _readModelRepository = readModelRepository;
    }

    /// <summary>
    /// Executes the query.
    /// </summary>
    /// <returns>The Purchase Order DTO.</returns>
    public async Task<PurchaseOrderDto?> Handle(GetPurchaseOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var purchaseOrder = await _readModelRepository.GetByIdAsync(request.Id);

        if (purchaseOrder == null)
        {
            return null;
        }

        // Manual mapping (or use AutoMapper)
        return new PurchaseOrderDto
        {
            Id = purchaseOrder.Id,
            TenantId = purchaseOrder.TenantId,
            SupplierId = purchaseOrder.SupplierId,
            OrderDate = purchaseOrder.OrderDate,
            Status = purchaseOrder.Status,
            TotalAmount = purchaseOrder.TotalAmount,
            LineItems = purchaseOrder.LineItems.Select(li => new PurchaseOrderLineItemDto
            {
                Id = li.Id,
                ItemId = li.ItemId,
                Description = li.Description,
                Quantity = li.Quantity,
                UnitPrice = li.UnitPrice,
                TotalPrice = li.TotalPrice,
                QuantityReceived = li.QuantityReceived
            }).ToList()
        };
    }
}
