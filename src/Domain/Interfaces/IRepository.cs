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
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StorIA.Core.Domain.Interfaces
{
    /// <summary>
    /// Defines the standard contract for a generic repository.
    /// </summary>
    /// <typeparam name="T">The entity type this repository manages. Must be a class.</typeparam>
    /// <remarks>
    /// This interface provides basic CRUD operations. Concrete implementations should handle
    /// provider-specific logic (EF Core, MongoDB, etc.).
    /// </remarks>
    public interface IRepository<T> where T : class
    {
        /// <summary>
        /// Retrieves an entity by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the entity.</param>
        /// <returns>
        /// A task that represents the asynchronous operation.
        /// The task result contains the entity if found; otherwise, <c>null</c>.
        /// </returns>
        Task<T?> GetByIdAsync(Guid id);

        /// <summary>
        /// Retrieves all entities of type <typeparamref name="T"/>.
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation.
        /// The task result contains a collection of all entities.
        /// </returns>
        /// <performance>
        /// Be cautious when using this method on large datasets as it may load all records into memory.
        /// </performance>
        Task<IEnumerable<T>> GetAllAsync();

        /// <summary>
        /// Adds a new entity to the repository.
        /// </summary>
        /// <param name="entity">The entity to add. Must not be null.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task AddAsync(T entity);

        /// <summary>
        /// Marks an existing entity as updated.
        /// </summary>
        /// <param name="entity">The entity to update. Must not be null.</param>
        void Update(T entity);

        /// <summary>
        /// Marks an entity for removal.
        /// </summary>
        /// <param name="entity">The entity to remove. Must not be null.</param>
        void Remove(T entity);
    }
}
