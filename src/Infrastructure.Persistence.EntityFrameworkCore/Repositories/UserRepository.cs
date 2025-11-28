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
    /// Concrete implementation of the <see cref="IUserRepository"/> using Entity Framework Core.
    /// Responsible for managing <see cref="User"/> aggregate persistence and complex queries like pagination.
    /// </summary>
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserRepository"/> class.
        /// </summary>
        /// <param name="context">The database context for data operations.</param>
        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        // --- Standard CRUD and Query Methods ---

        /// <inheritdoc />
        public async Task<User?> GetByIdAsync(Guid id) => await _context.Users.FindAsync(id);

        /// <inheritdoc />
        public async Task<User?> GetByEmailAsync(string email)
        {
            var normalizedEmail = email.ToLowerInvariant();
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == normalizedEmail);
        }

        /// <inheritdoc />
        /// <remarks>
        /// <para>
        /// This method performs deep eager loading of the user's security context, including:
        /// <list type="bullet">
        /// <item>Assigned Roles and their associated Permissions.</item>
        /// <item>Directly assigned Custom Permissions.</item>
        /// </list>
        /// </para>
        /// <para>
        /// This is essential for the authentication and authorization processes to avoid N+1 queries when checking permissions.
        /// </para>
        /// </remarks>
        public async Task<User?> GetByEmailWithPermissionsAsync(string email)
        {
            var normalizedEmail = email.ToLowerInvariant();
            return await _context.Users
                .Include(u => u.Roles)
                    .ThenInclude(r => r.Permissions)
                        .ThenInclude(rp => rp.Permission)
                .Include(u => u.CustomPermissions)
                    .ThenInclude(up => up.Permission)
                .FirstOrDefaultAsync(u => u.Email == normalizedEmail);
        }

        /// <inheritdoc />
        public async Task<IEnumerable<User>> GetAllAsync() => await _context.Users.AsNoTracking().ToListAsync();

        /// <inheritdoc />
        public async Task AddAsync(User user) => await _context.Users.AddAsync(user);

        /// <inheritdoc />
        public void Update(User user) => _context.Users.Update(user);

        /// <inheritdoc />
        public void Remove(User user) => _context.Users.Remove(user);

        /// <inheritdoc />
        public async Task DeleteAsync(Guid id)
        {
            var userToDelete = await GetByIdAsync(id);
            if (userToDelete != null) _context.Users.Remove(userToDelete);
        }

        /// <inheritdoc />
        public async Task<int> CountActiveAsync() => await _context.Users.CountAsync(u => u.IsActive);

        /// <inheritdoc />
        public async Task<int> CountAsync(Expression<Func<User, bool>> predicate)
        {
            return await _context.Users.CountAsync(predicate);
        }

        /// <inheritdoc />
        public async Task<User?> FirstOrDefaultAsync(Expression<Func<User, bool>> predicate)
        {
            return await _context.Users.FirstOrDefaultAsync(predicate);
        }


        // --- Advanced Query Method for Pagination, Searching, and Sorting ---

        /// <summary>
        /// Asynchronously retrieves a paginated, filtered, and sorted list of users based on the provided query parameters.
        /// </summary>
        /// <param name="queryParams">An object containing parameters for pagination (page number, page size),
        /// searching (search term), and sorting (sort by, sort order).</param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains a <see cref="PagedResult{User}"/>
        /// object with the list of users for the current page and pagination metadata.
        /// </returns>
        /// <remarks>
        /// <para>
        /// This method builds a dynamic LINQ query based on the input parameters.
        /// </para>
        /// <para>
        /// <b>Sorting:</b> Supports sorting by 'fullname', 'email', and 'createdat'. Defaults to 'fullname'.
        /// </para>
        /// <para>
        /// <b>Filtering:</b> The search term filters by partial match on FullName or Email (case-insensitive).
        /// </para>
        /// </remarks>
        /// <performance>
        /// Uses <c>AsNoTracking()</c> to avoid the overhead of change tracking for read-only display logic.
        /// </performance>
        public async Task<PagedResult<User>> GetPagedAsync(QueryParameters queryParams)
        {
            // Start with a base query, using AsNoTracking for read-only performance optimization.
            var query = _context.Users.AsNoTracking();

            // Apply the search filter if a search term is provided.
            if (!string.IsNullOrWhiteSpace(queryParams.SearchTerm))
            {
                var searchTerm = queryParams.SearchTerm.Trim().ToLower();
                query = query.Where(u =>
                    u.FullName.ToLower().Contains(searchTerm) ||
                    u.Email.ToLower().Contains(searchTerm)
                );
            }

            // Define a dictionary to map sortable column names to their corresponding property expressions.
            var sortColumns = new Dictionary<string, Expression<Func<User, object>>>
            {
                ["fullname"] = u => u.FullName,
                ["email"] = u => u.Email,
                ["createdat"] = u => u.CreatedAt
            };

            // Apply dynamic sorting based on the query parameters.
            var sortColumn = queryParams.SortBy?.ToLower() ?? "fullname";
            if (sortColumns.TryGetValue(sortColumn, out var orderByExpression))
            {
                query = queryParams.SortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(orderByExpression)
                    : query.OrderBy(orderByExpression);
            }
            else
            {
                // Default to sorting by FullName if the specified column is invalid.
                query = query.OrderBy(u => u.FullName);
            }

            // Get the total count of items that match the filter criteria *before* applying pagination.
            var totalCount = await query.CountAsync();

            // Apply pagination to the query.
            var pagedQuery = query
                .Skip((queryParams.PageNumber - 1) * queryParams.PageSize)
                .Take(queryParams.PageSize);

            // Execute the final query to retrieve the users for the current page.
            var users = await pagedQuery.ToListAsync();

            // Return the paged result.
            return new PagedResult<User>(users, totalCount, queryParams.PageNumber, queryParams.PageSize);
        }
    }
}
