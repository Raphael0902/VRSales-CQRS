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

namespace StorIA.Core.Domain.Entities
{
    /// <summary>
    /// Defines a granular access control capability within the system.
    /// </summary>
    /// <remarks>
    /// Permissions are the atomic units of authorization (e.g., "invoices:create", "reports:view").
    /// They are typically assigned to Roles, but can be granted directly to Users.
    /// </remarks>
    public class Permission : BaseEntity
    {
        /// <summary>
        /// Gets the unique string identifier of the permission (e.g., "users.manage").
        /// </summary>
        /// <value>
        /// A string following the resource:action naming convention.
        /// </value>
        public string Name { get; private set; }

        /// <summary>
        /// Gets a human-readable description of what the permission allows.
        /// </summary>
        public string Description { get; private set; }

        /// <summary>
        /// Private constructor for ORM.
        /// </summary>
        private Permission()
        {
            Name = string.Empty;
            Description = string.Empty;
        }

        /// <summary>
        /// Creates a new permission definition.
        /// </summary>
        /// <param name="name">The canonical permission key.</param>
        /// <param name="description">The display description.</param>
        public Permission(string name, string description)
        {
            Id = Guid.NewGuid();
            Name = name;
            Description = description;
        }
    }
}
