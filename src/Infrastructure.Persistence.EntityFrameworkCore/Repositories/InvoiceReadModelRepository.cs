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
using StorIA.Core.Application.Financials.Queries;
using StorIA.Core.Application.Sales.Queries;
using StorIA.Core.Domain.ReadModels;

namespace StorIA.Infrastructure.Persistence.EntityFrameworkCore.Repositories
{
    /// <summary>
    /// Repository for querying Invoice read models.
    /// Supports projections for invoice listings and reports.
    /// </summary>
    public class InvoiceReadModelRepository : ReadModelRepository<InvoiceReadModel>, IInvoiceReadModelRepository
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InvoiceReadModelRepository"/> class.
        /// </summary>
        /// <param name="context">The database context.</param>
        public InvoiceReadModelRepository(AppDbContext context) : base(context)
        {
        }

        /// <summary>
        /// Retrieves a paginated list of invoices based on the specified query.
        /// </summary>
        /// <param name="query">The query parameters.</param>
        /// <returns>A paged result of <see cref="InvoiceDto"/>.</returns>
        /// <performance>
        /// Eagerly loads line items and projects directly to DTOs for efficient data retrieval.
        /// </performance>
        public async Task<PagedResult<InvoiceDto>> GetInvoicesAsync(GetInvoicesQuery query)
        {
            var dbQuery = _context.Set<InvoiceReadModel>()
                .Include(i => i.LineItems) // Eager load line items
                .AsNoTracking();

            // Future enhancement: Add filtering based on query parameters (e.g., status, customerId)

            var totalRecords = await dbQuery.CountAsync();

            var items = await dbQuery
                .OrderByDescending(i => i.IssueDate)
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(i => new InvoiceDto
                {
                    Id = i.Id,
                    TenantId = i.TenantId,
                    SalesOrderId = i.SalesOrderId,
                    CustomerId = i.CustomerId,
                    CustomerName = i.CustomerName,
                    IssueDate = i.IssueDate,
                    DueDate = i.DueDate,
                    Status = i.Status,
                    TotalAmount = i.TotalAmount,
                    LineItems = i.LineItems.Select(li => new InvoiceLineItemDto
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

            return new PagedResult<InvoiceDto>(items, totalRecords, query.PageNumber, query.PageSize);
        }
    }
}
