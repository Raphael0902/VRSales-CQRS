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

using Microsoft.AspNetCore.Authorization;

namespace StorIA.Infrastructure.Security
{
    /// <summary>
    /// Declarative attribute for enforcing permission-based authorization on Controllers or Actions.
    /// </summary>
    /// <example>
    /// <code>
    /// [HasPermission("item.create")]
    /// public IActionResult CreateItem(...)
    /// </code>
    /// </example>
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, Inherited = false)]
    public class HasPermissionAttribute : AuthorizeAttribute
    {
        /// <summary>
        /// Gets the identifier of the required permission.
        /// </summary>
        public string Permission { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="HasPermissionAttribute"/>.
        /// </summary>
        /// <param name="permission">The permission string (e.g., "users:read").</param>
        public HasPermissionAttribute(string permission) : base("HasPermission")
        {
            Permission = permission;
        }
    }
}
