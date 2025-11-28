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
using System.Security.Claims;
using System.Threading.Tasks;

using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Application.Interfaces
{
    /// <summary>
    /// Defines the contract for a service that handles Just-in-Time (JIT) user provisioning.
    /// </summary>
    public interface IUserProvisioningService
    {
        /// <summary>
        /// Provisions a user based on the claims from an external identity provider.
        /// If the user does not exist, a new user is created.
        /// If the user exists, their information is updated based on the claims.
        /// </summary>
        /// <param name="identityProviderId">The ID of the identity provider.</param>
        /// <param name="claims">The claims from the external identity provider.</param>
        /// <returns>The created or updated user.</returns>
        Task<User> ProvisionUserAsync(Guid identityProviderId, IEnumerable<Claim> claims);
    }
}
