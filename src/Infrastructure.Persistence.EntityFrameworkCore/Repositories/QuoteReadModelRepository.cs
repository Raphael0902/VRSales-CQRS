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

using Microsoft.EntityFrameworkCore;

using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Application.Sales.Queries;
using StorIA.Core.Domain.ReadModels;

namespace StorIA.Infrastructure.Persistence.EntityFrameworkCore.Repositories
{
    /// <summary>
    /// Repository for querying Quote read models.
    /// Supports projections for quote listings.
    /// </summary>
    public class QuoteReadModelRepository : IQuoteReadModelRepository
    {
        private readonly AppDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="QuoteReadModelRepository"/> class.
        /// </summary>
        /// <param name="context">The database context.</param>
        public QuoteReadModelRepository(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retrieves a paginated list of quotes based on the specified query.
        /// </summary>
        /// <param name="query">The query parameters.</param>
        /// <returns>A paged result of <see cref="QuoteDto"/>.</returns>
        /// <performance>
        /// Eagerly loads line items and projects directly to DTOs.
        /// </performance>
        public async Task<PagedResult<QuoteDto>> GetQuotesAsync(GetQuotesQuery query)
        {
            var dbQuery = _context.Set<QuoteReadModel>()
                .Include(q => q.LineItems) // Eager load line items
                .AsNoTracking();

            // Future enhancement: Add filtering based on query parameters (e.g., status, customerId)

            var totalRecords = await dbQuery.CountAsync();

            var items = await dbQuery
                .OrderByDescending(q => q.IssueDate)
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(q => new QuoteDto
                {
                    Id = q.Id,
                    TenantId = q.TenantId,
                    CustomerId = q.CustomerId,
                    CustomerName = q.CustomerName,
                    IssueDate = q.IssueDate,
                    ValidUntil = q.ValidUntil,
                    Status = q.Status,
                    TotalAmount = q.TotalAmount,
                    LineItems = q.LineItems.Select(li => new QuoteLineItemDto
                    {
                        Id = li.Id,
                        ItemId = li.ItemId,
                        Description = li.Description,
                        Quantity = li.Quantity,
                        UnitPrice = li.UnitPrice,
                        TotalPrice = li.TotalPrice
                    }).ToList()
                })
                .ToListAsync();

            return new PagedResult<QuoteDto>(items, totalRecords, query.PageNumber, query.PageSize);
        }
    }
}
