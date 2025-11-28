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
using StorIA.Core.Application.DTOs.ReadModels;

namespace StorIA.Core.Application.Interfaces
{
    /// <summary>
    /// Defines the contract for a repository that queries the MovementReadModel.
    /// </summary>
    public interface IMovementReadModelRepository
    {
        /// <summary>
        /// Finds a movement read model by its unique identifier.
        /// </summary>
        /// <param name="id">The ID of the movement to find.</param>
        /// <returns>The found MovementReadModel, or null if not found.</returns>
        Task<MovementReadModel?> GetByIdAsync(Guid id);

        /// <summary>
        /// Retrieves all movement records for a specific item.
        /// </summary>
        /// <param name="itemId">The ID of the item.</param>
        /// <returns>A collection of MovementReadModel for the specified item.</returns>
        Task<IEnumerable<MovementReadModel>> GetByItemIdAsync(Guid itemId);

        /// <summary>
        /// Retrieves all movement records for a specific user.
        /// </summary>
        /// <param name="userId">The ID of the user.</param>
        /// <returns>A collection of MovementReadModel for the specified user.</returns>
        Task<IEnumerable<MovementReadModel>> GetByUserIdAsync(Guid userId);

        /// <summary>
        /// Retrieves a paginated list of movements.
        /// </summary>
        /// <param name="queryParams">The parameters for filtering and pagination.</param>
        /// <returns>A paged result of MovementReadModel.</returns>
        Task<PagedResult<MovementReadModel>> GetPagedAsync(QueryParameters queryParams);

        /// <summary>
        /// Counts the number of movements within a given date range.
        /// </summary>
        /// <param name="startDate">The start date of the range.</param>
        /// <param name="endDate">The end date of the range.</param>
        /// <returns>The number of movements in the range.</returns>
        Task<int> CountByDateRangeAsync(DateTime startDate, DateTime endDate);
    }
}
