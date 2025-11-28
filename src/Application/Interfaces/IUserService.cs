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
    /// Defines the contract for the user management service.
    /// Responsible for CRUD operations and other business logic related to users.
    /// </summary>
    public interface IUserService
    {
        /// <summary>
        /// Registers a new user in the system.
        /// </summary>
        /// <param name="request">The DTO containing the data for the new user registration.</param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains a DTO 
        /// with the newly created user's data upon success.
        /// Throws an exception (e.g., ValidationException) if the email already exists or if the data is invalid.
        /// </returns>
        Task<UserDto> RegisterUserAsync(RegisterUserRequestDto request);

        // Note for future development: Additional methods can be implemented here.
        /// <summary>
        /// Retrieves a user by their unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the user.</param>
        /// <returns>A DTO representing the found user, or null if not found.</returns>
        Task<UserDto> GetUserByIdAsync(Guid id);

        /// <summary>
        /// Updates a user's details by an administrator.
        /// </summary>
        /// <param name="userId">The ID of the user to update.</param>
        /// <param name="request">A DTO containing the fields to update.</param>
        /// <returns>The updated user DTO.</returns>
        Task<UserDto> UpdateUserAsync(Guid userId, UpdateUserRequestDto request);

        /// <summary>
        /// Deletes a user from the system.
        /// </summary>
        /// <param name="userId">The ID of the user to delete.</param>
        /// <returns>A boolean indicating if the deletion was successful.</returns>
        Task<bool> DeleteUserAsync(Guid userId);

        /// <summary>
        /// Updates the profile details of a specific user.
        /// </summary>
        /// <param name="userId">The ID of the user whose profile will be updated.</param>
        /// <param name="request">The DTO containing the new profile data.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the user DTO with the updated data.</returns>
        Task<UserDto> UpdateProfileAsync(Guid userId, UpdateProfileRequestDto request);

        /// <summary>
        /// Changes a specific user's password after verifying the current password.
        /// </summary>
        /// <param name="userId">The ID of the user whose password will be changed.</param>
        /// <param name="request">The DTO containing the current and new passwords.</param>
        /// <returns>A task that represents the asynchronous operation. The task result is true if the password was changed successfully.</returns>
        Task<bool> ChangePasswordAsync(Guid userId, ChangePasswordRequestDto request);

        /// <summary>
        /// Retrieves a paginated list of all users in the system.
        /// </summary>
        /// <param name="queryParams">The parameters for searching, sorting, and pagination.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a paged result of all user DTOs.</returns>
        Task<PagedResult<UserDto>> GetAllUsersAsync(QueryParameters queryParams);
    }
}
