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
    /// Repository for querying Customer read models.
    /// Used for listing customers and retrieving their details.
    /// </summary>
    public class CustomerReadModelRepository : ICustomerReadModelRepository
    {
        private readonly AppDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomerReadModelRepository"/> class.
        /// </summary>
        /// <param name="context">The database context.</param>
        public CustomerReadModelRepository(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retrieves a paginated list of customers based on the specified query.
        /// </summary>
        /// <param name="query">The query parameters.</param>
        /// <returns>A paged result of <see cref="CustomerDto"/>.</returns>
        /// <remarks>
        /// The query projects address fields into nested <see cref="AddressDto"/> objects.
        /// </remarks>
        /// <performance>
        /// Uses <c>AsNoTracking()</c> and projection to DTOs for efficient read performance.
        /// </performance>
        public async Task<PagedResult<CustomerDto>> GetCustomersAsync(GetCustomersQuery query)
        {
            var dbQuery = _context.Set<CustomerReadModel>().AsNoTracking();

            var totalRecords = await dbQuery.CountAsync();

            var items = await dbQuery
                .OrderBy(c => c.Name)
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(c => new CustomerDto
                {
                    Id = c.Id,
                    TenantId = c.TenantId,
                    Name = c.Name,
                    TaxId = c.TaxId,
                    IsActive = c.IsActive,
                    BillingAddress = new AddressDto
                    {
                        Street = c.BillingStreet,
                        City = c.BillingCity,
                        State = c.BillingState,
                        PostalCode = c.BillingPostalCode,
                        Country = c.BillingCountry
                    },
                    ShippingAddress = new AddressDto
                    {
                        Street = c.ShippingStreet,
                        City = c.ShippingCity,
                        State = c.ShippingState,
                        PostalCode = c.ShippingPostalCode,
                        Country = c.ShippingCountry
                    }
                })
                .ToListAsync();

            return new PagedResult<CustomerDto>(items, totalRecords, query.PageNumber, query.PageSize);
        }
    }
}
