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
    /// Represents the request body for an authenticated user to change their own password.
    /// </summary>
    /// <remarks>
    /// This DTO is used in a secure endpoint that requires the user to be logged in.
    /// It includes the user's current password for verification, along with the new password
    /// and a confirmation field to prevent typos. Server-side validation will check if the
    /// current password is correct and if the new password meets the system's complexity requirements.
    /// </remarks>
    public class ChangePasswordRequestDto
    {
        /// <summary>
        /// Gets or sets the user's current password. This is required to verify the user's identity.
        /// </summary>
        public string CurrentPassword { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the user's desired new password.
        /// </summary>
        public string NewPassword { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the confirmation of the new password. This must match the <see cref="NewPassword"/> field.
        /// </summary>
        public string ConfirmNewPassword { get; set; } = string.Empty;
    }
}
