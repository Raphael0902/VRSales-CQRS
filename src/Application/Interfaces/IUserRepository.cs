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
    /// Defines the contract for a User repository.
    /// It abstracts the data access logic for the User entity, allowing the application layer
    /// to manage users without knowing the details of the database implementation.
    /// </summary>
    public interface IUserRepository
    {
        /// <summary>
        /// Finds a user by their unique identifier.
        /// </summary>
        /// <param name="id">The ID of the user to find.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the User object if found; otherwise, null.</returns>
        Task<User?> GetByIdAsync(Guid id);

        /// <summary>
        /// Finds a user by their email address. This method is crucial for the login process.
        /// </summary>
        /// <param name="email">The email of the user to find.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the User object if found; otherwise, null.</returns>
        Task<User?> GetByEmailAsync(string email);

        /// <summary>
        /// Finds a user by their email address, including all their roles and permissions, for authorization purposes.
        /// </summary>
        /// <param name="email">The email of the user to find.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the User object with permissions loaded, or null if not found.</returns>
        Task<User?> GetByEmailWithPermissionsAsync(string email);

        /// <summary>
        /// Retrieves a collection of all users registered in the system.
        /// </summary>
        /// <returns>A task that represents the asynchronous operation. The task result contains a collection of all users.</returns>
        Task<IEnumerable<User>> GetAllAsync();

        /// <summary>
        /// Adds a new user to the repository.
        /// </summary>
        /// <param name="user">The User entity to be added.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task AddAsync(User user);

        /// <summary>
        /// Updates an existing user in the repository.
        /// </summary>
        /// <param name="user">The User entity with the updated data.</param>
        void Update(User user);

        /// <summary>
        /// Marks a user entity for deletion.
        /// </summary>
        /// <param name="user">The user entity to remove.</param>
        void Remove(User user);

        /// <summary>
        /// Removes a user from the repository by their ID.
        /// </summary>
        /// <param name="id">The ID of the user to be removed.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task DeleteAsync(Guid id);

        /// <summary>
        /// Returns a paginated list of users, applying search and sorting filters.
        /// </summary>
        /// <param name="queryParams">The parameters for searching, sorting, and pagination.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a paged result with the users and pagination metadata.</returns>
        Task<PagedResult<User>> GetPagedAsync(QueryParameters queryParams);

        /// <summary>
        /// Counts the total number of active users in the system.
        /// </summary>
        /// <returns>A task that represents the asynchronous operation. The task result contains the count of active users.</returns>
        Task<int> CountActiveAsync();

        /// <summary>
        /// Counts the number of users that satisfy a given condition.
        /// </summary>
        /// <param name="predicate">The condition to filter users.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the count of users.</returns>
        Task<int> CountAsync(System.Linq.Expressions.Expression<Func<User, bool>> predicate);

        /// <summary>
        /// Finds the first user that satisfies a given condition.
        /// </summary>
        /// <param name="predicate">The condition to filter users.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the User object if found; otherwise, null.</returns>
        Task<User?> FirstOrDefaultAsync(System.Linq.Expressions.Expression<Func<User, bool>> predicate);
    }
}
