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
using System.Linq.Expressions;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;

using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Interfaces.Repositories;

namespace StorIA.Infrastructure.Persistence.EntityFrameworkCore.Repositories
{
    /// <summary>
    /// A generic repository implementation specialized for CQRS Read Models.
    /// </summary>
    /// <typeparam name="TReadModel">The type of the read model entity.</typeparam>
    /// <remarks>
    /// <para>
    /// This repository provides standardized access to the "Read" side of the CQRS architecture.
    /// Unlike the write-side repositories, these are optimized for querying and projection.
    /// </para>
    /// </remarks>
    public class ReadModelRepository<TReadModel> : IReadModelRepository<TReadModel> where TReadModel : class
    {
        /// <summary>
        /// The database context.
        /// </summary>
        protected readonly AppDbContext _context;

        private readonly DbSet<TReadModel> _dbSet;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReadModelRepository{TReadModel}"/> class.
        /// </summary>
        /// <param name="context">The database context.</param>
        public ReadModelRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<TReadModel>();
        }

        /// <summary>
        /// Asynchronously retrieves a read model by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier.</param>
        /// <returns>A task containing the read model if found; otherwise, null.</returns>
        public virtual async Task<TReadModel?> GetByIdAsync(Guid id)
        {
            return await _dbSet.FindAsync(id);
        }

        /// <summary>
        /// Asynchronously adds a new read model instance.
        /// </summary>
        /// <param name="entity">The entity to add.</param>
        /// <returns>A task representing the operation.</returns>
        /// <remarks>
        /// Used by the projection engine when creating new read models from events.
        /// </remarks>
        public async Task AddAsync(TReadModel entity)
        {
            await _dbSet.AddAsync(entity);
        }

        /// <summary>
        /// Updates an existing read model instance.
        /// </summary>
        /// <param name="entity">The entity to update.</param>
        /// <returns>A completed task.</returns>
        /// <remarks>
        /// Marks the entity as modified in the change tracker. Persistence occurs on SaveChanges.
        /// </remarks>
        public Task UpdateAsync(TReadModel entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            return Task.CompletedTask;
        }

        /// <summary>
        /// Asynchronously deletes a read model by its identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the entity to delete.</param>
        /// <returns>A task representing the operation.</returns>
        public async Task DeleteAsync(Guid id)
        {
            var entity = await _dbSet.FindAsync(id);
            if (entity != null)
            {
                _dbSet.Remove(entity);
            }
        }

        /// <summary>
        /// Asynchronously finds read models matching a specific predicate.
        /// </summary>
        /// <param name="predicate">The filtering condition.</param>
        /// <returns>A collection of matching read models.</returns>
        public async Task<IEnumerable<TReadModel>> FindAsync(Expression<Func<TReadModel, bool>> predicate)
        {
            return await _dbSet.Where(predicate).ToListAsync();
        }

        /// <summary>
        /// Asynchronously retrieves a paged list of all read models.
        /// </summary>
        /// <param name="pageNumber">The page number (1-based).</param>
        /// <param name="pageSize">The number of items per page.</param>
        /// <returns>A task containing the paged result.</returns>
        public async Task<PagedResult<TReadModel>> GetAllPagedAsync(int pageNumber, int pageSize)
        {
            var count = await _dbSet.CountAsync();
            var items = await _dbSet.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            return new PagedResult<TReadModel>(items, count, pageNumber, pageSize);
        }
    }
}
