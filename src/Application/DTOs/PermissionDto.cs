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
    /// Represents a Data Transfer Object for a permission.
    /// </summary>
    /// <remarks>
    /// This DTO provides a client-friendly representation of a single, fine-grained permission
    /// within the application's authorization system (e.g., "users:read", "items:delete").
    /// It is used for displaying and managing permissions and their assignments to roles.
    /// </remarks>
    public class PermissionDto
    {
        /// <summary>Gets or sets the unique identifier of the permission.</summary>
        public Guid Id { get; set; }

        /// <summary>Gets or sets the unique name of the permission (e.g., "policies:create").</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>Gets or sets a human-readable description of what the permission allows.</summary>
        public string Description { get; set; } = string.Empty;
    }
}
