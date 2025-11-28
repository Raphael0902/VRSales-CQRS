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
    /// Represents the request body for an authenticated user to update their own profile information.
    /// </summary>
    /// <remarks>
    /// This DTO is used in a secure endpoint where a logged-in user can modify their
    /// personal details, such as their name and email address. The handler for this request will
    /// apply the changes to the currently authenticated user's record.
    /// </remarks>
    public class UpdateProfileRequestDto
    {
        /// <summary>
        /// Gets or sets the user's new full name.
        /// </summary>
        public string FullName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the user's new email address.
        /// </summary>
        public string Email { get; set; } = string.Empty;
    }
}
