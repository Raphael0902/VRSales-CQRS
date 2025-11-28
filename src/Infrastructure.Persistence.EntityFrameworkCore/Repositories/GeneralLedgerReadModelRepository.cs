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
using System.Threading.Tasks;

using MediatR;

using Microsoft.EntityFrameworkCore;

using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Financials.Queries;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.ReadModels;

namespace StorIA.Infrastructure.Persistence.EntityFrameworkCore.Repositories
{
    /// <summary>
    /// Repository for querying the General Ledger.
    /// Supports complex filtering for financial reporting.
    /// </summary>
    public class GeneralLedgerReadModelRepository : IGeneralLedgerReadModelRepository
    {
        private readonly AppDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="GeneralLedgerReadModelRepository"/> class.
        /// </summary>
        /// <param name="context">The database context.</param>
        public GeneralLedgerReadModelRepository(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retrieves a paginated list of general ledger entries based on date range and account filters.
        /// </summary>
        /// <param name="query">The query parameters containing filters and pagination options.</param>
        /// <returns>A paged result of <see cref="GeneralLedgerEntryDto"/>.</returns>
        /// <remarks>
        /// Applies conditional filtering based on the presence of start date, end date, and account ID.
        /// </remarks>
        /// <performance>
        /// Uses <c>AsNoTracking()</c> for efficient read performance.
        /// </performance>
        public async Task<PagedResult<GeneralLedgerEntryDto>> GetGeneralLedgerAsync(GetGeneralLedgerQuery query)
        {
            var dbQuery = _context.Set<GeneralLedgerReadModel>().AsNoTracking();

            // Apply filters
            if (query.StartDate.HasValue)
            {
                dbQuery = dbQuery.Where(gl => gl.Date >= query.StartDate.Value);
            }
            if (query.EndDate.HasValue)
            {
                dbQuery = dbQuery.Where(gl => gl.Date <= query.EndDate.Value);
            }
            if (query.AccountId.HasValue)
            {
                dbQuery = dbQuery.Where(gl => gl.AccountId == query.AccountId.Value);
            }

            var totalRecords = await dbQuery.CountAsync();

            var items = await dbQuery
                .OrderBy(gl => gl.Date)
                .ThenBy(gl => gl.JournalEntryId)
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(gl => new GeneralLedgerEntryDto
                {
                    TransactionId = gl.TransactionId,
                    JournalEntryId = gl.JournalEntryId,
                    Date = gl.Date,
                    Description = gl.Description,
                    AccountId = gl.AccountId,
                    AccountName = gl.AccountName,
                    AccountCode = gl.AccountCode,
                    Debit = gl.Debit,
                    Credit = gl.Credit
                })
                .ToListAsync();

            return new PagedResult<GeneralLedgerEntryDto>(items, totalRecords, query.PageNumber, query.PageSize);
        }
    }
}
