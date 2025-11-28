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
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StorIA.Core.Application.DTOs
{
    /// <summary>
    /// Represents the request body for assigning a collection of permissions to a specific role.
    /// </summary>
    /// <remarks>
    /// This DTO is used in API endpoints responsible for managing Role-Based Access Control (RBAC).
    /// It encapsulates the necessary identifiers for the target role and the permissions to be granted.
    /// The associated handler will typically replace all existing permissions for the role with the new set provided.
    /// </remarks>
    public class AssignPermissionsToRoleRequestDto
    {
        /// <summary>
        /// Gets or sets the unique identifier of the role to which permissions will be assigned.
        /// </summary>
        [Required]
        public Guid RoleId { get; set; }

        /// <summary>
        /// Gets or sets a list of unique identifiers for the permissions to be assigned to the role.
        /// </summary>
        [Required]
        public List<Guid> PermissionIds { get; set; } = new List<Guid>();
    }
}
