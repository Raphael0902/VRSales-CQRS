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
namespace StorIA.Core.Domain.Entities
{
    /// <summary>
    /// Represents a direct assignment of a permission to a specific user.
    /// </summary>
    /// <remarks>
    /// Used for fine-grained overrides. Can explicitly grant or revoke (deny) a permission,
    /// potentially overriding role-based inheritance.
    /// </remarks>
    public class UserPermission : BaseEntity
    {
        /// <summary>
        /// Gets the identifier of the target user.
        /// </summary>
        public Guid UserId { get; private set; }

        /// <summary>
        /// Gets the navigation property to the user.
        /// </summary>
        public virtual User User { get; private set; }

        /// <summary>
        /// Gets the identifier of the assigned permission.
        /// </summary>
        public Guid PermissionId { get; private set; }

        /// <summary>
        /// Gets the navigation property to the permission.
        /// </summary>
        public virtual Permission Permission { get; private set; }

        /// <summary>
        /// Gets a value indicating the effect of this assignment.
        /// </summary>
        /// <value>
        /// <c>true</c> to explicitly grant the permission; <c>false</c> to explicitly deny/revoke it.
        /// </value>
        public bool IsGranted { get; private set; }

        /// <summary>
        /// Private constructor for ORM.
        /// </summary>
        private UserPermission()
        {
            User = null!;
            Permission = null!;
        }

        /// <summary>
        /// Creates a new user-permission binding.
        /// </summary>
        /// <param name="userId">The target user.</param>
        /// <param name="permissionId">The permission to assign.</param>
        /// <param name="isGranted">The effect of the assignment.</param>
        public UserPermission(Guid userId, Guid permissionId, bool isGranted) : this()
        {
            Id = Guid.NewGuid();
            UserId = userId;
            PermissionId = permissionId;
            IsGranted = isGranted;
        }
    }
}
