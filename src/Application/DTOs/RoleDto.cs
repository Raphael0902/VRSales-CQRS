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

namespace StorIA.Core.Application.DTOs
{
    /// <summary>
    /// Represents a Data Transfer Object for a user role.
    /// </summary>
    /// <remarks>
    /// This DTO is the client-facing representation of a role in the application's RBAC system.
    /// It includes the role's identity, its name, and a denormalized list of permission names
    /// associated with it for efficient display in a UI.
    /// </remarks>
    public class RoleDto
    {
        /// <summary>Gets or sets the unique identifier of the role.</summary>
        public Guid Id { get; set; }

        /// <summary>Gets or sets the unique name of the role.</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>Gets or sets a value indicating whether the role is a system role that cannot be modified or deleted.</summary>
        public bool IsImmutable { get; set; }

        /// <summary>Gets or sets the list of permission names granted by this role.</summary>
        public List<string> Permissions { get; set; } = new List<string>();
    }
}
