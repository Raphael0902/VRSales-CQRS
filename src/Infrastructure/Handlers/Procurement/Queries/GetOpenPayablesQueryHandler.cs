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
using StorIA.Core.Application.Features.Procurement.Queries;
using StorIA.Core.Application.Interfaces.Repositories;
using StorIA.Core.Domain.Enums;
using StorIA.Core.Domain.ReadModels;

namespace StorIA.Infrastructure.Handlers.Procurement.Queries;

/// <summary>
/// Retrieves all unpaid Supplier Invoices.
/// Used for Accounts Payable reporting.
/// </summary>
public class GetOpenPayablesQueryHandler : IRequestHandler<GetOpenPayablesQuery, IEnumerable<SupplierInvoiceReadModel>>
{
    private readonly IReadModelRepository<SupplierInvoiceReadModel> _repository;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetOpenPayablesQueryHandler"/>.
    /// </summary>
    public GetOpenPayablesQueryHandler(IReadModelRepository<SupplierInvoiceReadModel> repository)
    {
        _repository = repository;
    }

    /// <summary>
    /// Executes the query.
    /// </summary>
    /// <returns>A collection of invoices that are not in 'Paid' status.</returns>
    public async Task<IEnumerable<SupplierInvoiceReadModel>> Handle(GetOpenPayablesQuery request, CancellationToken cancellationToken)
    {
        return await _repository.FindAsync(i => i.Status != SupplierInvoiceStatus.Paid);
    }
}
