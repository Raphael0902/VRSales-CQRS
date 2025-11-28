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
using System.Linq;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Authorization;

namespace StorIA.Infrastructure.Security
{
    /// <summary>
    /// Evaluates whether the current user meets the <see cref="HasPermissionRequirement"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Logic:</b>
    /// Checks the user's claims for a claim of type "permission" that matches the required value.
    /// This relies on the JWT generator or Identity Provider flattening roles/permissions into these claims.
    /// </para>
    /// </remarks>
    public class PermissionAuthorizationHandler : AuthorizationHandler<HasPermissionRequirement>
    {
        /// <summary>
        /// Asynchronously determines whether the requirement is satisfied.
        /// </summary>
        /// <param name="context">The authorization context containing the user principal.</param>
        /// <param name="requirement">The requirement to evaluate.</param>
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, HasPermissionRequirement requirement)
        {
            if (string.IsNullOrWhiteSpace(requirement.Permission))
            {
                // Safety: If the requirement is malformed, do not authorize.
                return Task.CompletedTask;
            }

            // O(N) scan of claims. Efficient for typical claim set sizes (< 100).
            if (context.User.HasClaim("permission", requirement.Permission))
            {
                context.Succeed(requirement);
            }

            // Note: We do not call context.Fail() to allow other handlers (if any) to participate,
            // though for this specific requirement, it's usually binary.
            return Task.CompletedTask;
        }
    }
}
