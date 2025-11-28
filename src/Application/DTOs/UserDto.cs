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
using System;

namespace StorIA.Core.Application.DTOs
{
    /// <summary>
    /// Represents a safe, public-facing Data Transfer Object for a user.
    /// </summary>
    /// <remarks>
    /// This DTO is used to transfer user information to clients. It intentionally omits sensitive
    /// data like password hashes. It provides a clean representation of a user for display
    /// in administrative UIs or as part of other data models.
    /// </remarks>
    public class UserDto
    {
        /// <summary>Gets or sets the unique identifier for the user.</summary>
        public Guid Id { get; set; }

        /// <summary>Gets or sets the user's full name.</summary>
        public string FullName { get; set; } = string.Empty;

        /// <summary>Gets or sets the user's email address.</summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>Gets or sets the name of the role assigned to the user.</summary>
        public string Role { get; set; } = string.Empty;

        /// <summary>Gets or sets a value indicating whether the user's account is active.</summary>
        public bool IsActive { get; set; }

        /// <summary>Gets or sets the date and time when the user account was created.</summary>
        public DateTime CreatedAt { get; set; }
    }
}
