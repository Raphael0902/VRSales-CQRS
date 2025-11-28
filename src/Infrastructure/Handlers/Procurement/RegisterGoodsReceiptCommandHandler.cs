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
/// Processes the receipt of physical goods against a Purchase Order.
/// </summary>
public class RegisterGoodsReceiptCommandHandler : IRequestHandler<RegisterGoodsReceiptCommand, Guid>
{
    private readonly IAggregateRepository<GoodsReceipt> _repository;
    private readonly IUserResolverService _userResolver;

    /// <summary>
    /// Initializes a new instance of the <see cref="RegisterGoodsReceiptCommandHandler"/>.
    /// </summary>
    public RegisterGoodsReceiptCommandHandler(IAggregateRepository<GoodsReceipt> repository, IUserResolverService userResolver)
    {
        _repository = repository;
        _userResolver = userResolver;
    }

    /// <summary>
    /// Creates a Goods Receipt record.
    /// </summary>
    /// <param name="request">The receipt details including PO reference and quantity.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The ID of the created GoodsReceipt.</returns>
    public async Task<Guid> Handle(RegisterGoodsReceiptCommand request, CancellationToken cancellationToken)
    {
        var tenantId = _userResolver.GetTenantId();
        var userId = _userResolver.GetUserId();

        // Factory ensures lot number and location are valid if required.
        var goodsReceipt = GoodsReceipt.Create(
            tenantId,
            request.PurchaseOrderId,
            request.PurchaseOrderLineItemId,
            request.QuantityReceived,
            userId,
            request.LotNumber,
            request.Location
        );

        await _repository.SaveAsync(goodsReceipt);

        return goodsReceipt.Id;
    }
}
