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
    /// Represents the request body for obtaining a new access token using a refresh token.
    /// </summary>
    /// <remarks>
    /// This DTO is used by clients to refresh an authentication session when the original
    /// access token (<see cref="AuthResultDto.Token"/>) has expired. The client sends the
    /// long-lived <see cref="AuthResultDto.RefreshToken"/> to a dedicated endpoint, which,
    /// if the refresh token is valid, returns a new <see cref="AuthResultDto"/>.
    /// </remarks>
    public class RefreshTokenRequestDto
    {
        /// <summary>
        /// Gets or sets the refresh token provided to the client during the initial login.
        /// </summary>
        [Required]
        public string RefreshToken { get; set; } = string.Empty;
    }
}
