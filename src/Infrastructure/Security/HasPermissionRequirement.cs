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
using Microsoft.AspNetCore.Authorization;

namespace StorIA.Infrastructure.Security
{
    /// <summary>
    /// Definition of the requirement for the Permission-based Authorization Policy.
    /// This object carries the parameters (the specific permission) needed by the <see cref="PermissionAuthorizationHandler"/>.
    /// </summary>
    public class HasPermissionRequirement : IAuthorizationRequirement
    {
        /// <summary>
        /// The specific permission string required to satisfy this requirement.
        /// </summary>
        public string Permission { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="HasPermissionRequirement"/>.
        /// </summary>
        /// <param name="permission">The permission key.</param>
        public HasPermissionRequirement(string permission)
        {
            Permission = permission;
        }
    }
}
