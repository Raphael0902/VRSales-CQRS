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

using StorIA.Core.Domain;
using StorIA.Core.Domain.Interfaces;

namespace StorIA.Infrastructure.Persistence.EntityFrameworkCore;

/// <summary>
/// A generic repository implementation providing standard CRUD operations.
/// </summary>
/// <typeparam name="TEntity">The type of the entity. Must be a class derived from <see cref="BaseEntity"/>.</typeparam>
/// <remarks>
/// <para>
/// This class serves as the base for all entity-specific repositories, offering a uniform
/// way to access the database. It delegates strict persistence operations to the underlying
/// <see cref="DbContext"/>.
/// </para>
/// <para>
/// Note: Operations like <see cref="AddAsync"/>, <see cref="Update"/>, and <see cref="Remove"/>
/// only modify the <see cref="DbContext"/> change tracker. The changes are not committed to the
/// database until <c>SaveChangesAsync()</c> is called on the context (usually via the Unit of Work).
/// </para>
/// </remarks>
public class Repository<TEntity> : IRepository<TEntity> where TEntity : class
{
    /// <summary>
    /// The database context used to interact with the underlying database.
    /// </summary>
    protected readonly AppDbContext _context;

    /// <summary>
    /// The DB set representing the collection of entities of type <typeparamref name="TEntity"/>.
    /// </summary>
    protected readonly DbSet<TEntity> _dbSet;

    /// <summary>
    /// Initializes a new instance of the <see cref="Repository{TEntity}"/> class.
    /// </summary>
    /// <param name="context">The database context.</param>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="context"/> is null.</exception>
    public Repository(AppDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _dbSet = context.Set<TEntity>();
    }

    /// <summary>
    /// Asynchronously retrieves an entity by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the entity.</param>
    /// <returns>
    /// A task that represents the asynchronous operation. The task result contains the entity found,
    /// or <c>null</c> if no entity with the specified ID exists.
    /// </returns>
    public virtual async Task<TEntity?> GetByIdAsync(Guid id)
    {
        return await _dbSet.FindAsync(id);
    }

    /// <summary>
    /// Asynchronously retrieves all entities of type <typeparamref name="TEntity"/>.
    /// </summary>
    /// <returns>
    /// A task that represents the asynchronous operation. The task result contains a collection
    /// of all entities.
    /// </returns>
    /// <performance>
    /// Be cautious when using this method on large datasets as it loads all records into memory.
    /// Consider using pagination or filtering via <see cref="Find"/> for large tables.
    /// </performance>
    public virtual async Task<IEnumerable<TEntity>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }

    /// <summary>
    /// Finds entities that satisfy a specified condition.
    /// </summary>
    /// <param name="predicate">A function to test each element for a condition.</param>
    /// <returns>
    /// An <see cref="IQueryable{TEntity}"/> that contains elements from the input sequence that satisfy the condition.
    /// </returns>
    /// <remarks>
    /// The returned <see cref="IQueryable{TEntity}"/> allows for further composition (e.g., sorting, paging)
    /// before the query is executed against the database.
    /// </remarks>
    public virtual IQueryable<TEntity> Find(Expression<Func<TEntity, bool>> predicate)
    {
        return _dbSet.Where(predicate);
    }

    /// <summary>
    /// Asynchronously adds a new entity to the context.
    /// </summary>
    /// <param name="entity">The entity to add.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <remarks>
    /// The entity is added to the <see cref="DbContext"/> in the <c>Added</c> state.
    /// Persistence occurs only when <c>SaveChangesAsync</c> is called.
    /// </remarks>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="entity"/> is null.</exception>
    public virtual async Task AddAsync(TEntity entity)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));
        await _dbSet.AddAsync(entity);
    }

    /// <summary>
    /// Updates an existing entity in the context.
    /// </summary>
    /// <param name="entity">The entity to update.</param>
    /// <remarks>
    /// This method attaches the entity to the context and sets its state to <c>Modified</c>.
    /// Persistence occurs only when <c>SaveChangesAsync</c> is called.
    /// </remarks>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="entity"/> is null.</exception>
    public virtual void Update(TEntity entity)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));
        _dbSet.Attach(entity);
        _context.Entry(entity).State = EntityState.Modified;
    }

    /// <summary>
    /// Removes an entity from the context.
    /// </summary>
    /// <param name="entity">The entity to remove.</param>
    /// <remarks>
    /// The entity is marked as <c>Deleted</c>.
    /// Persistence (physical deletion or soft-delete) occurs only when <c>SaveChangesAsync</c> is called.
    /// </remarks>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="entity"/> is null.</exception>
    public virtual void Remove(TEntity entity)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));
        _dbSet.Remove(entity);
    }
}
