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

namespace StorIA.Core.Domain.Entities
{
    /// <summary>
    /// Represents a security role defining a set of permissions within a tenant.
    /// </summary>
    /// <remarks>
    /// Roles act as containers for permissions (RBAC). A user assigned to a role
    /// inherits all permissions associated with that role.
    /// Some system roles (e.g., Admin) may be marked as <see cref="IsImmutable"/> to prevent accidental modification.
    /// </remarks>
    public class Role : BaseEntity
    {
        /// <summary>
        /// Gets the identifier of the tenant where this role is defined.
        /// </summary>
        public Guid TenantId { get; private set; }

        /// <summary>
        /// Gets the display name of the role (e.g., "Inventory Manager").
        /// </summary>
        public string Name { get; private set; }

        /// <summary>
        /// Gets a value indicating whether this role is a protected system role.
        /// </summary>
        /// <remarks>
        /// Immutable roles cannot be renamed or deleted by standard users.
        /// </remarks>
        public bool IsImmutable { get; private set; }

        /// <summary>
        /// Gets the set of permission mappings associated with this role.
        /// </summary>
        public virtual ICollection<RolePermission> Permissions { get; private set; } = new List<RolePermission>();

        /// <summary>
        /// Gets the collection of users assigned to this role.
        /// </summary>
        public virtual ICollection<User> Users { get; private set; } = new List<User>();

        /// <summary>
        /// Private constructor for ORM.
        /// </summary>
        private Role()
        {
            Name = string.Empty;
        }

        /// <summary>
        /// Creates a new role definition.
        /// </summary>
        /// <param name="tenantId">The scope of the role.</param>
        /// <param name="name">The unique name of the role within the tenant.</param>
        /// <param name="isImmutable">If true, prevents future modification of critical properties.</param>
        public Role(Guid tenantId, string name, bool isImmutable = false)
        {
            Id = Guid.NewGuid();
            TenantId = tenantId;
            Name = name;
            IsImmutable = isImmutable;
        }
    }
}
