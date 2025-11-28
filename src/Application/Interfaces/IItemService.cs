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

namespace StorIA.Core.Application.Interfaces
{
    /// <summary>
    /// Defines the contract for the item management service.
    /// Responsible for the business logic of item CRUD operations.
    /// </summary>
    public interface IItemService
    {
        /// <summary>
        /// Creates a new item in the inventory.
        /// </summary>
        /// <param name="request">The DTO containing the data for the new item.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the DTO of the newly created item.</returns>
        Task<ItemDto> CreateItemAsync(CreateItemRequestDto request);

        /// <summary>
        /// Finds an item by its unique identifier.
        /// </summary>
        /// <param name="id">The ID of the item to retrieve.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the item's DTO if found; otherwise, null.</returns>
        Task<ItemDto> GetItemByIdAsync(Guid id);

        /// <summary>
        /// Retrieves a paginated list of all items in the inventory.
        /// </summary>
        /// <param name="queryParams">The parameters for searching, sorting, and pagination.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a paginated result of all item DTOs.</returns>
        Task<PagedResult<ItemDto>> GetAllItemsAsync(QueryParameters queryParams);

        /// <summary>
        /// Updates the data of an existing item.
        /// </summary>
        /// <param name="id">The ID of the item to be updated.</param>
        /// <param name="request">The DTO with the new data for the item.</param>
        /// <returns>A task that represents the asynchronous operation. The task result is true if the update was successful; otherwise, false if the item was not found.</returns>
        Task<bool> UpdateItemAsync(Guid id, UpdateItemRequestDto request);

        /// <summary>
        /// Removes an item from the inventory.
        /// </summary>
        /// <param name="id">The ID of the item to be removed.</param>
        /// <returns>A task that represents the asynchronous operation. The task result is true if the deletion was successful; otherwise, false if the item was not found.</returns>
        Task<bool> DeleteItemAsync(Guid id);
    }
}
