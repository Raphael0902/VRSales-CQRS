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
/// Handles the approval of a Supplier Invoice for payment.
/// </summary>
public class ApproveSupplierInvoiceCommandHandler : IRequestHandler<ApproveSupplierInvoiceCommand>
{
    private readonly IAggregateRepository<SupplierInvoice> _repository;

    /// <summary>
    /// Initializes a new instance of the <see cref="ApproveSupplierInvoiceCommandHandler"/>.
    /// </summary>
    public ApproveSupplierInvoiceCommandHandler(IAggregateRepository<SupplierInvoice> repository)
    {
        _repository = repository;
    }

    /// <summary>
    /// Approves the invoice.
    /// </summary>
    public async Task Handle(ApproveSupplierInvoiceCommand request, CancellationToken cancellationToken)
    {
        var supplierInvoice = await _repository.GetByIdAsync(request.SupplierInvoiceId);

        if (supplierInvoice == null)
        {
            return;
        }

        supplierInvoice.Approve();

        await _repository.SaveAsync(supplierInvoice);
    }
}
