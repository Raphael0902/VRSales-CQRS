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
using System.Linq;
using System.Security.Claims;

using Microsoft.AspNetCore.Http;

using StorIA.Core.Application.Common.Interfaces;
using StorIA.Core.Application.Common.Services;
using StorIA.Core.Domain.Entities;

namespace StorIA.Infrastructure.Services;

/// <summary>
/// Provides the canonical implementation of <see cref="IStoriaPrincipalResolver"/>.
/// Acts as the bridge between the low-level Identity mechanism (Claims) and the domain's authorization model (<see cref="StoriaPrincipal"/>).
/// </summary>
/// <remarks>
/// <para>
/// This service is designed to be agnostic of the hosting environment (web vs. background worker) by depending on
/// <see cref="IPrincipalContext"/> rather than <see cref="IHttpContextAccessor"/> directly for claim resolution.
/// </para>
/// <para>
/// <b>Invariants:</b>
/// <list type="bullet">
/// <item>Returns <see cref="StoriaPrincipal.Anonymous"/> if the user is not authenticated.</item>
/// <item>Throws <see cref="InvalidOperationException"/> only if authentication claims are malformed (e.g., missing sub).</item>
/// </list>
/// </para>
/// </remarks>
public class StoriaPrincipalResolver : IStoriaPrincipalResolver
{
    private readonly IPrincipalContext _principalContext;
    private readonly IHttpContextAccessor _httpContextAccessor;

    /// <summary>
    /// Initializes a new instance of the <see cref="StoriaPrincipalResolver"/>.
    /// </summary>
    /// <param name="principalContext">The context provider for the current security principal.</param>
    /// <param name="httpContextAccessor">Used for accessing HTTP-specific items if necessary.</param>
    public StoriaPrincipalResolver(IPrincipalContext principalContext, IHttpContextAccessor httpContextAccessor)
    {
        _principalContext = principalContext;
        _httpContextAccessor = httpContextAccessor;
    }

    /// <summary>
    /// Transforming the raw <see cref="ClaimsPrincipal"/> into a strongly-typed <see cref="StoriaPrincipal"/>.
    /// </summary>
    /// <returns>
    /// An immutable <see cref="StoriaPrincipal"/> object containing the user's ID, tenant, roles, and permissions.
    /// Returns <see cref="StoriaPrincipal.Anonymous"/> if no user is logged in.
    /// </returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown if the authenticated user's token is missing the required 'sub' (Subject) or 'nameid' claim.
    /// </exception>
    /// <performance>
    /// Performs linear scans on the Claims collection. O(N) where N is the number of claims.
    /// Allocates new lists for roles and permissions on every call.
    /// </performance>
    public StoriaPrincipal GetCurrentPrincipal()
    {
        var user = _principalContext.Principal;

        // FAST-EXIT: If not authenticated, return the Null Object pattern implementation.
        if (user?.Identity?.IsAuthenticated != true)
        {
            return StoriaPrincipal.Anonymous;
        }

        // Normalize NameIdentifier/Sub claim
        var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)
                          ?? user.FindFirst("sub");

        if (!Guid.TryParse(userIdClaim?.Value, out var userId))
        {
            throw new InvalidOperationException("User ID claim is missing or invalid in the security context.");
        }

        var tenantIdClaim = user.FindFirst("tenant_id");
        Guid.TryParse(tenantIdClaim?.Value, out var tenantId);

        // Materialize collections immediately to avoid deferred execution issues later
        var permissions = user.FindAll("permission").Select(c => c.Value).ToHashSet();
        var roles = user.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();

        // Retrieve the HomeRegion for Data Residency enforcement
        var homeRegion = user.FindFirst("home_region")?.Value;

        return new StoriaPrincipal(userId, tenantId, permissions, roles, new Dictionary<string, string>(), homeRegion);
    }

    /// <summary>
    /// Returns the raw <see cref="ClaimsPrincipal"/> from the underlying context.
    /// </summary>
    /// <remarks>
    /// Use this method when you need access to the original, untransformed claims,
    /// such as for Just-In-Time (JIT) provisioning flows or debugging.
    /// </remarks>
    /// <returns>The current <see cref="ClaimsPrincipal"/> or null.</returns>
    public ClaimsPrincipal? GetClaimsPrincipal()
    {
        return _principalContext.Principal;
    }
}
