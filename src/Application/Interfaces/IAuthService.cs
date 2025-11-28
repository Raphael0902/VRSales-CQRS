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
    /// Defines the contract for the authentication service.
    /// Responsible for validating user credentials and issuing access tokens.
    /// </summary>
    public interface IAuthService
    {
        /// <summary>
        /// Attempts to authenticate a user based on the provided email and password.
        /// </summary>
        /// <param name="email">The user's email address.</param>
        /// <param name="password">The user's plain text password.</param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains
        /// an <see cref="AuthResultDto"/> object with the JWT and user information upon successful authentication.
        /// Returns null if authentication fails (e.g., user not found, incorrect password, or inactive account).
        /// </returns>
        Task<AuthResultDto?> LoginAsync(string email, string password);

        /// <summary>
        /// Generates a new pair of JWT and Refresh Token using a valid, existing refresh token.
        /// </summary>
        /// <param name="refreshToken">The refresh token provided by the client.</param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains
        /// a new <see cref="AuthResultDto"/> object upon success.
        /// Returns null if the refresh token is invalid, expired, or has been revoked.
        /// </returns>
        Task<AuthResultDto?> RefreshTokenAsync(string refreshToken);

        /// <summary>
        /// Generates a token for a user who has been authenticated by an external provider.
        /// </summary>
        /// <param name="user">The user object.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains an <see cref="AuthResultDto"/> object.</returns>
        Task<AuthResultDto> GenerateTokenForUserAsync(StorIA.Core.Domain.Entities.User user);
    }
}
