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
    /// Represents the request body for registering a new user with local credentials.
    /// </summary>
    /// <remarks>
    /// This DTO is used in the public user registration endpoint. It contains the essential
    /// information required to create a new user account, including their name, email, password,
    /// and initial role. The handler for this request will perform validation, hash the password,
    /// and create the new user entity.
    /// </remarks>
    public class RegisterUserRequestDto
    {
        /// <summary>
        /// Gets or sets the user's full name.
        /// </summary>
        public string FullName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the user's email address, which will be used as their login username.
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the plain text password for the new user. It must meet the system's complexity requirements.
        /// </summary>
        public string Password { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the name of the role to be initially assigned to the user (e.g., "Admin", "Operator").
        /// </summary>
        public string Role { get; set; } = string.Empty;
    }
}
