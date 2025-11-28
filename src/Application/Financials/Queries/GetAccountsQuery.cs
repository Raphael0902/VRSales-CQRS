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
    /// Represents a query to retrieve a paginated list of financial accounts.
    /// </summary>
    /// <param name="PageNumber">The page number of the result set to retrieve.</param>
    /// <param name="PageSize">The number of items to include per page.</param>
    /// <remarks>
    /// This query is used to fetch the chart of accounts in a paginated manner. The handler
    /// will return a <see cref="PagedResult{T}"/> containing the requested page of <see cref="AccountDto"/> objects.
    /// </remarks>
    public record GetAccountsQuery(
        int PageNumber,
        int PageSize
    ) : IRequest<PagedResult<AccountDto>>;
}
