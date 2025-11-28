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
    /// Repository responsible for querying Sales Order read models.
    /// Supports complex projections and pagination for sales reports and listings.
    /// </summary>
    public class SalesOrderReadModelRepository : ISalesOrderReadModelRepository
    {
        private readonly AppDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="SalesOrderReadModelRepository"/> class.
        /// </summary>
        /// <param name="context">The database context.</param>
        public SalesOrderReadModelRepository(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retrieves a paginated list of sales orders based on the specified query criteria.
        /// </summary>
        /// <param name="query">The query parameters including pagination settings.</param>
        /// <returns>
        /// A task that returns a <see cref="PagedResult{SalesOrderDto}"/> containing the projected sales order DTOs.
        /// </returns>
        /// <remarks>
        /// <para>
        /// This method performs a projection from the <see cref="SalesOrderReadModel"/> entity to the <see cref="SalesOrderDto"/>
        /// to optimize data transfer, ensuring only necessary data is returned to the client.
        /// </para>
        /// <para>
        /// It eagerly loads <see cref="SalesOrderReadModel.LineItems"/> to populate the order details.
        /// </para>
        /// </remarks>
        /// <performance>
        /// Uses <c>AsNoTracking()</c> since this is a read-only query.
        /// The projection to DTO happens in the database where possible to minimize data transfer.
        /// </performance>
        public async Task<PagedResult<SalesOrderDto>> GetSalesOrdersAsync(GetSalesOrdersQuery query)
        {
            var dbQuery = _context.Set<SalesOrderReadModel>()
                .Include(so => so.LineItems)
                .AsNoTracking();

            var totalRecords = await dbQuery.CountAsync();

            var items = await dbQuery
                .OrderByDescending(so => so.OrderDate)
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(so => new SalesOrderDto
                {
                    Id = so.Id,
                    TenantId = so.TenantId,
                    CustomerId = so.CustomerId,
                    CustomerName = so.CustomerName,
                    QuoteId = so.QuoteId,
                    OrderDate = so.OrderDate,
                    Status = so.Status,
                    TotalAmount = so.TotalAmount,
                    LineItems = so.LineItems.Select(li => new SalesOrderLineItemDto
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

            return new PagedResult<SalesOrderDto>(items, totalRecords, query.PageNumber, query.PageSize);
        }
    }
}
