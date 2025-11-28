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
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Financials.Queries;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.ReadModels;

namespace StorIA.Infrastructure.Persistence.EntityFrameworkCore.Repositories
{
    /// <summary>
    /// Repository for querying Account read models.
    /// Supports the financial Chart of Accounts view.
    /// </summary>
    public class AccountReadModelRepository : IAccountReadModelRepository
    {
        private readonly AppDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="AccountReadModelRepository"/> class.
        /// </summary>
        /// <param name="context">The database context.</param>
        public AccountReadModelRepository(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retrieves a paginated list of accounts based on the specified query.
        /// </summary>
        /// <param name="query">The query parameters.</param>
        /// <returns>A paged result of <see cref="AccountDto"/>.</returns>
        /// <performance>
        /// Uses <c>AsNoTracking()</c> for efficient read-only access.
        /// Projects directly to DTO to minimize data transfer.
        /// </performance>
        public async Task<PagedResult<AccountDto>> GetAccountsAsync(GetAccountsQuery query)
        {
            var dbQuery = _context.Set<AccountReadModel>().AsNoTracking();

            var totalRecords = await dbQuery.CountAsync();

            var items = await dbQuery
                .OrderBy(a => a.Code)
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(a => new AccountDto
                {
                    Id = a.Id,
                    TenantId = a.TenantId,
                    Name = a.Name,
                    Code = a.Code,
                    Type = a.Type,
                    ParentAccountId = a.ParentAccountId,
                    IsActive = a.IsActive,
                    CurrentBalance = a.CurrentBalance
                })
                .ToListAsync();

            return new PagedResult<AccountDto>(items, totalRecords, query.PageNumber, query.PageSize);
        }

        /// <summary>
        /// Retrieves an account by its unique name (case-insensitive).
        /// </summary>
        /// <param name="name">The name of the account.</param>
        /// <returns>The <see cref="AccountReadModel"/> if found; otherwise, null.</returns>
        public async Task<AccountReadModel?> GetAccountByNameAsync(string name)
        {
            return await _context.Set<AccountReadModel>()
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Name.ToLower() == name.ToLower());
        }

        /// <summary>
        /// Retrieves a list of accounts by their unique identifiers.
        /// </summary>
        /// <param name="accountIds">The collection of account IDs to retrieve.</param>
        /// <returns>A collection of <see cref="AccountReadModel"/>.</returns>
        public async Task<IEnumerable<AccountReadModel>> GetAccountsByIdsAsync(IEnumerable<Guid> accountIds)
        {
            return await _context.Set<AccountReadModel>()
                .AsNoTracking()
                .Where(a => accountIds.Contains(a.Id))
                .ToListAsync();
        }
    }
}
