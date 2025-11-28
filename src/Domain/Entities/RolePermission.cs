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
    /// Represents the many-to-many relationship between Roles and Permissions.
    /// </summary>
    public class RolePermission
    {
        /// <summary>
        /// Gets the identifier of the role.
        /// </summary>
        public Guid RoleId { get; set; }

        /// <summary>
        /// Gets the navigation property to the role.
        /// </summary>
        public virtual Role Role { get; set; } = null!;

        /// <summary>
        /// Gets the identifier of the permission.
        /// </summary>
        public Guid PermissionId { get; set; }

        /// <summary>
        /// Gets the navigation property to the permission.
        /// </summary>
        public virtual Permission Permission { get; set; } = null!;
    }
}
