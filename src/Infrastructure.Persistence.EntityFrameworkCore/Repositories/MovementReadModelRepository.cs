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

using Microsoft.EntityFrameworkCore;

using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.DTOs.ReadModels;
using StorIA.Core.Application.Interfaces;

namespace StorIA.Infrastructure.Persistence.EntityFrameworkCore.Repositories
{
    /// <summary>
    /// Implements the repository for querying MovementReadModel data.
    /// Provides methods for filtering and analyzing stock movements.
    /// </summary>
    public class MovementReadModelRepository : IMovementReadModelRepository
    {
        private readonly AppDbContext _dbContext;

        /// <summary>
        /// Initializes a new instance of the <see cref="MovementReadModelRepository"/> class.
        /// </summary>
        /// <param name="dbContext">The database context.</param>
        public MovementReadModelRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <inheritdoc />
        public async Task<MovementReadModel?> GetByIdAsync(Guid id)
        {
            return await _dbContext.MovementReadModels.AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        /// <inheritdoc />
        public async Task<IEnumerable<MovementReadModel>> GetByItemIdAsync(Guid itemId)
        {
            return await _dbContext.MovementReadModels.AsNoTracking()
                .Where(m => m.ItemId == itemId)
                .OrderByDescending(m => m.MovementDate)
                .ToListAsync();
        }

        /// <inheritdoc />
        public async Task<IEnumerable<MovementReadModel>> GetByUserIdAsync(Guid userId)
        {
            return await _dbContext.MovementReadModels.AsNoTracking()
                .Where(m => m.UserId == userId)
                .OrderByDescending(m => m.MovementDate)
                .ToListAsync();
        }

        /// <inheritdoc />
        public async Task<PagedResult<MovementReadModel>> GetPagedAsync(QueryParameters queryParams)
        {
            var query = _dbContext.MovementReadModels.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(queryParams.SearchTerm))
            {
                var term = queryParams.SearchTerm.ToLower();
                query = query.Where(m => m.ItemName.ToLower().Contains(term) || m.ItemSku.ToLower().Contains(term) || m.UserFullName.ToLower().Contains(term));
            }

            var totalCount = await query.CountAsync();

            var pagedData = await query
                .OrderByDescending(m => m.MovementDate)
                .Skip((queryParams.PageNumber - 1) * queryParams.PageSize)
                .Take(queryParams.PageSize)
                .ToListAsync();

            return new PagedResult<MovementReadModel>(
                pagedData,
                totalCount,
                queryParams.PageNumber,
                queryParams.PageSize
            );
        }

        /// <inheritdoc />
        public async Task<int> CountByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _dbContext.MovementReadModels
                .AsNoTracking()
                .CountAsync(m => m.MovementDate >= startDate && m.MovementDate < endDate);
        }
    }
}
