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
using System;

using MediatR;

using StorIA.Core.Application.DTOs;

namespace StorIA.Core.Application.Financials.Queries
{
    /// <summary>
    /// Represents a query to retrieve a paginated and filtered list of entries from the general ledger.
    /// </summary>
    /// <param name="PageNumber">The page number to retrieve.</param>
    /// <param name="PageSize">The number of entries per page.</param>
    /// <param name="StartDate">An optional start date to filter entries.</param>
    /// <param name="EndDate">An optional end date to filter entries.</param>
    /// <param name="AccountId">An optional account ID to filter entries for a specific account.</param>
    /// <remarks>
    /// This query provides comprehensive filtering options for browsing the general ledger. The handler
    /// returns a <see cref="PagedResult{T}"/> of <see cref="GeneralLedgerEntryDto"/> objects.
    /// </remarks>
    public record GetGeneralLedgerQuery(
        int PageNumber,
        int PageSize,
        DateTime? StartDate,
        DateTime? EndDate,
        Guid? AccountId
    ) : IRequest<PagedResult<GeneralLedgerEntryDto>>;
}
