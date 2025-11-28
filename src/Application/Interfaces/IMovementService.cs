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
    /// Defines the contract for the stock movement management service.
    /// </summary>
    public interface IMovementService
    {
        /// <summary>
        /// Registers the checkout of one or more items from the stock to a user.
        /// The operation is handled asynchronously.
        /// </summary>
        /// <param name="request">The DTO with the details of the checkout movement.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task RegisterCheckoutAsync(RegisterMovementRequestDto request);

        /// <summary>
        /// Registers the return (check-in) of one or more items to the stock by a user.
        /// The operation is handled asynchronously.
        /// </summary>
        /// <param name="request">The DTO with the details of the return movement.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task RegisterCheckInAsync(RegisterMovementRequestDto request);

        /// <summary>
        /// Gets the movement history for a specific item.
        /// </summary>
        /// <param name="itemId">The ID of the item.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a collection of the item's movement DTOs.</returns>
        Task<IEnumerable<MovementDto>> GetMovementsByItemIdAsync(Guid itemId);

        /// <summary>
        /// Gets the movement history for a specific user.
        /// </summary>
        /// <param name="userId">The ID of the user.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a collection of the user's movement DTOs.</returns>
        Task<IEnumerable<MovementDto>> GetMovementsByUserIdAsync(Guid userId);

        /// <summary>
        /// Retrieves a paginated list of all movements in the system.
        /// </summary>
        /// <param name="queryParams">The parameters for searching, sorting, and pagination.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a paginated result of all movement DTOs.</returns>
        Task<PagedResult<MovementDto>> GetAllMovementsAsync(QueryParameters queryParams);

        /// <summary>
        /// Retrieves a specific movement by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the movement.</param>
        /// <returns>A DTO representing the found movement, or null if not found.</returns>
        Task<MovementDto> GetMovementByIdAsync(Guid id);
    }
}
