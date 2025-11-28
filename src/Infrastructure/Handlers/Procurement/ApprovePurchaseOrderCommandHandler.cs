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
using MediatR;
using StorIA.Core.Application.Features.Procurement.Commands;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;

namespace StorIA.Infrastructure.Handlers.Procurement;

/// <summary>
/// Handles the approval workflow for a Purchase Order.
/// </summary>
public class ApprovePurchaseOrderCommandHandler : IRequestHandler<ApprovePurchaseOrderCommand>
{
    private readonly IAggregateRepository<PurchaseOrder> _repository;

    /// <summary>
    /// Initializes a new instance of the <see cref="ApprovePurchaseOrderCommandHandler"/>.
    /// </summary>
    public ApprovePurchaseOrderCommandHandler(IAggregateRepository<PurchaseOrder> repository)
    {
        _repository = repository;
    }

    /// <summary>
    /// Transitions the Purchase Order state to Approved.
    /// </summary>
    /// <param name="request">The approval command.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    public async Task Handle(ApprovePurchaseOrderCommand request, CancellationToken cancellationToken)
    {
        var purchaseOrder = await _repository.GetByIdAsync(request.PurchaseOrderId);

        if (purchaseOrder == null)
        {
            // Idempotency: If not found, we can't approve.
            // In stricter modes, this should be a NotFoundException.
            return;
        }

        // State transition logic is encapsulated in the Domain Entity.
        purchaseOrder.Approve();

        await _repository.SaveAsync(purchaseOrder);
    }
}
