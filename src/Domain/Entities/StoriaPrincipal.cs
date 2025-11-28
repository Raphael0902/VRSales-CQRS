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

namespace StorIA.Core.Domain.Entities;

/// <summary>
/// Encapsulates the identity and security context of an authenticated user.
/// </summary>
/// <remarks>
/// Acts as the source of truth for all authorization decisions (RBAC and ABAC).
/// It aggregates user identity, tenant context, roles, permissions, and claims attributes
/// into a single immutable object passed through the request pipeline.
/// </remarks>
public class StoriaPrincipal
{
    /// <summary>
    /// Gets the unique immutable identifier of the user.
    /// </summary>
    public Guid UserId { get; }

    /// <summary>
    /// Gets the identifier of the tenant context for the current request.
    /// </summary>
    /// <value>
    /// The Tenant ID if the user is authenticated within a tenant; otherwise <c>null</c> (e.g., system admin or pre-login).
    /// </value>
    public Guid? TenantId { get; }

    /// <summary>
    /// Gets the explicit set of permissions granted to the user.
    /// </summary>
    /// <remarks>
    /// Includes both role-inherited permissions and direct user-level overrides.
    /// </remarks>
    public ISet<string> Permissions { get; }

    /// <summary>
    /// Gets the list of role names assigned to the user.
    /// </summary>
    public IReadOnlyList<string> Roles { get; }

    /// <summary>
    /// Gets a dictionary of user attributes derived from identity provider claims.
    /// </summary>
    /// <remarks>
    /// Used for Attribute-Based Access Control (ABAC) policies (e.g., "Department", "ClearanceLevel").
    /// </remarks>
    public IReadOnlyDictionary<string, string> Attributes { get; }

    /// <summary>
    /// Gets the data residency region code for the user's home tenant.
    /// </summary>
    /// <remarks>
    /// Critical for enforcing data sovereignty rules. Access to resources in other regions may be restricted.
    /// </remarks>
    public string? HomeRegion { get; }

    /// <summary>
    /// Creates a fully populated security principal.
    /// </summary>
    /// <param name="userId">The unique user ID.</param>
    /// <param name="tenantId">The context tenant ID.</param>
    /// <param name="permissions">The computed set of effective permissions.</param>
    /// <param name="roles">The assigned role names.</param>
    /// <param name="attributes">The claims-based attributes.</param>
    /// <param name="homeRegion">The tenant's home region code.</param>
    public StoriaPrincipal(Guid userId, Guid? tenantId, ISet<string> permissions, IReadOnlyList<string> roles, IReadOnlyDictionary<string, string> attributes, string? homeRegion)
    {
        UserId = userId;
        TenantId = tenantId;
        Permissions = permissions ?? new HashSet<string>();
        Roles = roles ?? new List<string>();
        Attributes = attributes ?? new Dictionary<string, string>();
        HomeRegion = homeRegion;
    }

    /// <summary>
    /// A default principal representing an unauthenticated request.
    /// </summary>
    public static readonly StoriaPrincipal Anonymous = new(Guid.Empty, null, new HashSet<string>(), new List<string>(), new Dictionary<string, string>(), null);
}
