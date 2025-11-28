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
/// Creates a new Purchase Order aggregate.
/// </summary>
public class CreatePurchaseOrderCommandHandler : IRequestHandler<CreatePurchaseOrderCommand, Guid>
{
    private readonly IAggregateRepository<PurchaseOrder> _repository;
    private readonly IUserResolverService _userResolver;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreatePurchaseOrderCommandHandler"/>.
    /// </summary>
    public CreatePurchaseOrderCommandHandler(IAggregateRepository<PurchaseOrder> repository, IUserResolverService userResolver)
    {
        _repository = repository;
        _userResolver = userResolver;
    }

    /// <summary>
    /// Executes the creation logic.
    /// </summary>
    /// <param name="request">Command with PO details and line items.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The ID of the newly created Purchase Order.</returns>
    public async Task<Guid> Handle(CreatePurchaseOrderCommand request, CancellationToken cancellationToken)
    {
        var tenantId = _userResolver.GetTenantId();

        var purchaseOrder = PurchaseOrder.Create(
            tenantId,
            request.SupplierId,
            request.LineItems
        );

        await _repository.SaveAsync(purchaseOrder);

        return purchaseOrder.Id;
    }
}
