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
using System.Linq.Expressions;

using Microsoft.EntityFrameworkCore;

using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;

namespace StorIA.Infrastructure.Persistence.EntityFrameworkCore.Repositories
{
    /// <summary>
    /// Concrete implementation of the <see cref="IItemRepository"/> using Entity Framework Core.
    /// Manages the persistence of <see cref="Item"/> entities, including support for dynamic fields.
    /// </summary>
    public class ItemRepository : IItemRepository
    {
        private readonly AppDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="ItemRepository"/> class.
        /// </summary>
        /// <param name="context">The database context to be used for data operations.</param>
        public ItemRepository(AppDbContext context)
        {
            _context = context;
        }

        /// <inheritdoc />
        /// <remarks>
        /// Includes eager loading of <see cref="Item.FieldValues"/> and their definitions to provide a complete item view.
        /// </remarks>
        public async Task<Item?> GetByIdAsync(Guid id)
        {
            return await _context.Items
                .Include(i => i.FieldValues)
                .ThenInclude(fv => fv.FieldDefinition)
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        /// <inheritdoc />
        /// <remarks>
        /// Includes eager loading of dynamic field values.
        /// Comparison of SKU is case-insensitive.
        /// </remarks>
        public async Task<Item?> GetBySkuAsync(string sku)
        {
            return await _context.Items
                .Include(i => i.FieldValues)
                .ThenInclude(fv => fv.FieldDefinition)
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.Sku.ToUpper() == sku.ToUpper());
        }

        /// <inheritdoc />
        public async Task AddAsync(Item item) => await _context.Items.AddAsync(item);

        /// <inheritdoc />
        public void Update(Item item) => _context.Items.Update(item);

        /// <inheritdoc />
        public async Task DeleteAsync(Guid id)
        {
            var item = await _context.Items.FindAsync(id);
            if (item != null) _context.Items.Remove(item);
        }

        /// <inheritdoc />
        public async Task<int> CountAsync() => await _context.Items.CountAsync();

        /// <summary>
        /// Retrieves a paginated list of items with support for sorting and searching on both static and dynamic fields.
        /// </summary>
        /// <param name="queryParams">The query parameters defining search criteria, sorting, and pagination.</param>
        /// <returns>A paged result of <see cref="Item"/> entities.</returns>
        /// <remarks>
        /// <para>
        /// <b>Search:</b> Filters items where the search term matches the Name, SKU, or any dynamic FieldValue.
        /// </para>
        /// <para>
        /// <b>Sorting:</b> Supports sorting by standard properties (Name, SKU, Quantity, CreatedAt).
        /// Also supports sorting by dynamic fields by specifying the field name. Note that dynamic field sorting
        /// currently treats all values as strings.
        /// </para>
        /// </remarks>
        /// <performance>
        /// Uses <c>AsNoTracking()</c>. The dynamic sorting involves a subquery which may have performance implications on very large datasets.
        /// </performance>
        public async Task<PagedResult<Item>> GetPagedAsync(QueryParameters queryParams)
        {
            var query = _context.Items
                .Include(i => i.FieldValues)
                .ThenInclude(fv => fv.FieldDefinition)
                .AsNoTracking();

            // Apply search filter
            if (!string.IsNullOrWhiteSpace(queryParams.SearchTerm))
            {
                var searchTerm = queryParams.SearchTerm.Trim().ToLower();
                query = query.Where(i =>
                    i.Name.ToLower().Contains(searchTerm) ||
                    i.Sku.ToLower().Contains(searchTerm) ||
                    i.FieldValues.Any(fv => fv.Value.ToLower().Contains(searchTerm))
                );
            }

            // Apply sorting
            var sortColumn = queryParams.SortBy?.ToLower() ?? "name";
            var sortOrderDesc = queryParams.SortOrder?.ToLower() == "desc";

            // Standard properties
            var standardSortColumns = new Dictionary<string, Expression<Func<Item, object>>>
            {
                ["name"] = i => i.Name,
                ["sku"] = i => i.Sku,
                ["quantity"] = i => i.Quantity,
                ["createdat"] = i => i.CreatedAt
            };

            if (standardSortColumns.TryGetValue(sortColumn, out var orderByExpression))
            {
                query = sortOrderDesc
                    ? query.OrderByDescending(orderByExpression)
                    : query.OrderBy(orderByExpression);
            }
            else
            {
                // Custom field sorting (as string)
                // This is a simplified implementation. It sorts based on the string value of the custom field.
                // For accurate sorting of numbers or dates, a more complex solution (e.g., dynamic expressions) would be needed.
                if (sortOrderDesc)
                {
                    query = query.OrderByDescending(i =>
                        i.FieldValues
                            .Where(fv => fv.FieldDefinition != null && fv.FieldDefinition.Name.ToLower() == sortColumn)
                            .Select(fv => fv.Value)
                            .FirstOrDefault() ?? string.Empty
                    );
                }
                else
                {
                    query = query.OrderBy(i =>
                        i.FieldValues
                            .Where(fv => fv.FieldDefinition != null && fv.FieldDefinition.Name.ToLower() == sortColumn)
                            .Select(fv => fv.Value)
                            .FirstOrDefault() ?? string.Empty
                    );
                }
            }

            var totalCount = await query.CountAsync();

            var pagedQuery = query
                .Skip((queryParams.PageNumber - 1) * queryParams.PageSize)
                .Take(queryParams.PageSize);

            var items = await pagedQuery.ToListAsync();

            return new PagedResult<Item>(items, totalCount, queryParams.PageNumber, queryParams.PageSize);
        }

        // The following methods are now obsolete and have been removed:
        // - GetAllAsync()
        // - GetByExpiryDateRangeAsync(DateTime startDate, DateTime endDate)
        // - CountExpiringInRangeAsync(DateTime startDate, DateTime endDate)
        // - GetAttributeDefinitionByNameAsync(string name, Guid tenantId)

        /// <inheritdoc />
        public async Task<Item?> GetByIdWithDetailsForUpdateAsync(Guid id)
        {
            return await _context.Items
                .Include(i => i.FieldValues)
                .SingleOrDefaultAsync(i => i.Id == id);
        }
    }
}
