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
    /// Represents the request body for creating a new user role.
    /// </summary>
    /// <remarks>
    /// This DTO is used in the API endpoint for role creation. It provides the necessary
    /// information to define a new role within the system's Role-Based Access Control (RBAC) framework.
    /// </remarks>
    public class CreateRoleRequestDto
    {
        /// <summary>
        /// Gets or sets the name of the new role.
        /// </summary>
        /// <value>The role name, which must be unique within the tenant.</value>
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
    }
}
