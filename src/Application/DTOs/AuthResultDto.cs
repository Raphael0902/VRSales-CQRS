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
namespace StorIA.Core.Application.DTOs
{
    /// <summary>
    /// Represents the successful result of an authentication attempt.
    /// </summary>
    /// <remarks>
    /// This DTO is returned to the client upon a successful login or token refresh. It contains all the
    /// necessary information for the client to manage its authenticated session, including the access token
    /// for API calls, a refresh token for obtaining new access tokens, and basic user information for display purposes.
    /// The properties are `init`-only to ensure the object is immutable after it's created.
    /// </remarks>
    public class AuthResultDto
    {
        /// <summary>
        /// Gets the JWT (JSON Web Token) access token.
        /// This token must be included in the 'Authorization' header (e.g., as a Bearer token)
        /// for all subsequent authenticated API requests.
        /// </summary>
        public string Token { get; init; } = string.Empty;

        /// <summary>
        /// Gets the unique identifier of the authenticated user.
        /// </summary>
        public Guid UserId { get; init; }

        /// <summary>
        /// Gets the full name of the authenticated user, suitable for display in a user interface.
        /// </summary>
        public string FullName { get; init; } = string.Empty;

        /// <summary>
        /// Gets the Coordinated Universal Time (UTC) date and time at which the access token will expire.
        /// </summary>
        public DateTime ExpiryDate { get; init; }

        /// <summary>
        /// Gets the refresh token, which can be used to obtain a new access token without
        /// requiring the user to re-enter their credentials.
        /// </summary>
        public string RefreshToken { get; init; } = string.Empty;
    }
}
