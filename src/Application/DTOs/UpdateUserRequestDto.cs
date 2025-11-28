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
    /// Represents the request body for an administrator to update a user's details.
    /// </summary>
    /// <remarks>
    /// This DTO is used in administrative endpoints for user management. It allows for partial
    /// updates, as all properties are nullable. The handler will only update the properties
    /// that are provided in the request body.
    /// </remarks>
    public class UpdateUserRequestDto
    {
        /// <summary>
        /// Gets or sets the user's new full name. If null, the name will not be updated.
        /// </summary>
        public string? FullName { get; set; }

        /// <summary>
        /// Gets or sets the user's new email address. If null, the email will not be updated.
        /// </summary>
        public string? Email { get; set; }

        /// <summary>
        /// Gets or sets the user's new role name. If null, the role will not be updated.
        /// </summary>
        public string? Role { get; set; }

        /// <summary>
        /// Gets or sets the user's new active status. If null, the status will not be updated.
        /// </summary>
        public bool? IsActive { get; set; }
    }
}
