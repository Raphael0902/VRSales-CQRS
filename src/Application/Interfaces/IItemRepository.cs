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
using StorIA.Core.Application.DTOs;
using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Application.Interfaces
{
    /// <summary>
    /// Defines the contract for an Item repository.
    /// This interface abstracts the data access logic from the application layer,
    /// allowing the persistence implementation to be changed without affecting business rules.
    /// </summary>
    public interface IItemRepository
    {
        /// <summary>
        /// Finds an item by its unique identifier.
        /// </summary>
        /// <param name="id">The ID of the item to find.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the Item object if found; otherwise, null.</returns>
        Task<Item?> GetByIdAsync(Guid id);

        /// <summary>
        /// Finds an item by its Stock Keeping Unit (SKU) code.
        /// </summary>
        /// <param name="sku">The SKU of the item to find.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the Item object if found; otherwise, null.</returns>
        Task<Item?> GetBySkuAsync(string sku);

        /// <summary>
        /// Adds a new item to the repository.
        /// </summary>
        /// <param name="item">The Item entity to be added.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task AddAsync(Item item);

        /// <summary>
        /// Updates an existing item in the repository.
        /// </summary>
        /// <param name="item">The Item entity with updated data.</param>
        void Update(Item item);

        /// <summary>
        /// Removes an item from the repository by its ID.
        /// </summary>
        /// <param name="id">The ID of the item to be removed.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task DeleteAsync(Guid id);

        /// <summary>
        /// Counts the total number of items.
        /// </summary>
        /// <returns>A task that represents the asynchronous operation. The task result contains the total number of items.</returns>
        Task<int> CountAsync();

        /// <summary>
        /// Retrieves a paginated list of items, applying search filters and sorting.
        /// </summary>
        /// <param name="queryParams">The parameters for searching, sorting, and pagination.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a paged result with the items and pagination metadata.</returns>
        Task<PagedResult<Item>> GetPagedAsync(QueryParameters queryParams);

        /// <summary>
        /// Gets a single item by its ID, including its related field values, with tracking enabled for updates.
        /// </summary>
        /// <param name="id">The unique identifier of the item.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the tracked Item entity, or null if not found.</returns>
        Task<Item?> GetByIdWithDetailsForUpdateAsync(Guid id);
    }
}
