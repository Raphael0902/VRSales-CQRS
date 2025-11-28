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
using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Application.Interfaces
{
    /// <summary>
    /// Defines the contract for a Refresh Token repository.
    /// </summary>
    public interface IRefreshTokenRepository
    {
        /// <summary>
        /// Finds a refresh token by its token string, including the associated user data.
        /// </summary>
        /// <param name="token">The token string to search for.</param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains
        /// the RefreshToken entity with the user loaded, or null if not found.
        /// </returns>
        Task<RefreshToken?> GetByTokenAsync(string token);

        /// <summary>
        /// Adds a new refresh token to the repository.
        /// </summary>
        /// <param name="token">The RefreshToken entity to be added.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task AddAsync(RefreshToken token);
    }
}
