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
using System.IdentityModel.Tokens.Jwt;
using System.Linq;

using Microsoft.AspNetCore.Http;

using StorIA.Core.Application.Interfaces;

namespace StorIA.Infrastructure.Services
{
    /// <summary>
    /// Provides a concrete implementation of <see cref="IUserResolverService"/> that resolves
    /// user identity and tenant context from the current HTTP request.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This service depends on <see cref="IHttpContextAccessor"/> and is strictly bound to the
    /// scope of an HTTP request. It extracts claims directly from the <see cref="System.Security.Claims.ClaimsPrincipal"/>.
    /// </para>
    /// <para>
    /// <b>Invariants:</b>
    /// <list type="bullet">
    /// <item>Requires an active HTTP Context.</item>
    /// <item>Requires the user to be authenticated.</item>
    /// <item>Requires specific claims ('tenantId', 'sub') to be present in the token.</item>
    /// </list>
    /// </para>
    /// </remarks>
    public class UserResolverService : IUserResolverService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserResolverService"/>.
        /// </summary>
        /// <param name="httpContextAccessor">
        /// Accessor for the current HTTP context. Must not be null.
        /// </param>
        public UserResolverService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        /// <summary>
        /// Retrieves the current Tenant ID from the authenticated user's claims.
        /// </summary>
        /// <returns>
        /// The <see cref="Guid"/> representing the tenant.
        /// </returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the 'tenantId' claim is missing, is not a valid GUID, or if the user is not authenticated.
        /// This is treated as a critical security failure in the context of multi-tenancy.
        /// </exception>
        public Guid GetTenantId()
        {
            // FAST-PATH: Direct access to Claims collection.
            // We assume the auth middleware has already validated the signature.
            var tenantIdClaim = _httpContextAccessor.HttpContext?.User?.Claims
                .FirstOrDefault(c => c.Type == "tenantId");

            if (tenantIdClaim == null || !Guid.TryParse(tenantIdClaim.Value, out var tenantId))
            {
                throw new InvalidOperationException("Tenant ID claim ('tenantId') is missing, invalid, or user is not authenticated.");
            }

            return tenantId;
        }

        /// <summary>
        /// Retrieves the current User ID from the authenticated user's claims.
        /// </summary>
        /// <returns>
        /// The <see cref="Guid"/> of the authenticated user.
        /// </returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the 'sub' (Subject) claim is missing or invalid.
        /// </exception>
        public Guid GetUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?.Claims
                .FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Sub);

            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
            {
                throw new InvalidOperationException("User ID claim ('sub') is missing, invalid, or user is not authenticated.");
            }

            return userId;
        }
    }
}
