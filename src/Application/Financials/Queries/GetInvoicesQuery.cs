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

using StorIA.Core.Application.DTOs;

namespace StorIA.Core.Application.Financials.Queries
{
    /// <summary>
    /// Represents a query to retrieve a paginated list of invoices.
    /// </summary>
    /// <param name="PageNumber">The page number of the result set.</param>
    /// <param name="PageSize">The number of items per page.</param>
    /// <remarks>
    /// This query is used to fetch a list of all invoices with pagination. The handler will return a
    /// <see cref="PagedResult{T}"/> containing a page of <see cref="InvoiceDto"/> objects.
    /// </remarks>
    public record GetInvoicesQuery(
        int PageNumber,
        int PageSize
    ) : IRequest<PagedResult<InvoiceDto>>;
}
