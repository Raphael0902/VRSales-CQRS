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
using System.ComponentModel.DataAnnotations;

namespace StorIA.Core.Application.DTOs
{
    /// <summary>
    /// Represents the request body for a user login attempt using email and password.
    /// </summary>
    /// <remarks>
    /// This DTO is used to deserialize the credentials from an HTTP request body for local authentication.
    /// It includes data annotations for basic, model-level validation.
    /// </remarks>
    public class LoginRequestDto
    {
        /// <summary>
        /// Gets or sets the email address of the user attempting to log in.
        /// </summary>
        [Required(ErrorMessage = "The Email field is required.")]
        [EmailAddress(ErrorMessage = "The provided email format is invalid.")]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the user's plain text password.
        /// </summary>
        [Required(ErrorMessage = "The Password field is required.")]
        public string Password { get; set; } = string.Empty;
    }
}
