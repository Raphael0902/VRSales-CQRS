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

namespace StorIA.Core.Application.Common.Attributes;

/// <summary>
/// Defines the authorization requirements for a MediatR request, decoupling authorization
/// from business logic in a Clean Architecture. This attribute is inspected by the
/// <c>AuthorizationBehaviour</c> pipeline to enforce security policies before a handler is invoked.
/// </summary>
/// <remarks>
/// This attribute provides a declarative mechanism similar to ASP.NET Core's [Authorize] attribute,
/// but it is applied to CQRS request classes (Commands and Queries) instead of HTTP endpoints.
/// It supports policy-based, role-based, and permission-based authorization models.
/// The authorization logic gives precedence to policies first, then permissions, then roles.
/// </remarks>
/// <threadsafety>
/// This attribute is immutable and thread-safe. It is safe to use in a multi-threaded environment.
/// </threadsafety>
/// <design>
/// The existence of this attribute is fundamental to enforcing application-level security.
/// It ensures that authorization is treated as a cross-cutting concern, preventing security
/// rules from leaking into application handlers and promoting a more maintainable and secure design.
/// Use this on any MediatR request class that requires a specific authorization level.
/// </design>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = true)]
public class AuthorizeAttribute : Attribute
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AuthorizeAttribute"/> class,
    /// indicating that simple authentication is required without specific policies, roles or permissions.
    /// </summary>
    public AuthorizeAttribute() { }

    /// <summary>
    /// Initializes a new instance of the <see cref="AuthorizeAttribute"/> class with a specific policy requirement.
    /// </summary>
    /// <param name="policy">
    /// The name of the authorization policy to enforce.
    /// This policy must be registered within the application's dependency injection container.
    /// </param>
    /// <remarks>
    /// Using policies is the preferred method for complex or reusable authorization rules,
    /// as it encapsulates the authorization logic in a single place.
    /// </remarks>
    public AuthorizeAttribute(string policy)
    {
        Policy = policy;
    }

    /// <summary>
    /// Gets or sets the policy name that determines access to the resource.
    /// </summary>
    /// <value>
    /// A string representing the name of the authorization policy.
    /// When specified, this property takes precedence over Permissions and Roles.
    /// </value>
    public string Policy { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a comma-delimited list of permissions required to access the resource.
    /// </summary>
    /// <value>
    /// A string containing one or more permission identifiers, separated by commas.
    /// The authenticated principal must possess ALL of the specified permissions.
    /// </value>
    /// <remarks>
    /// This provides a fine-grained, claims-based authorization check. It is typically
    /// evaluated after the Policy check has been considered.
    /// </remarks>
    public string Permissions { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a comma-delimited list of roles that are allowed to access the resource.
    /// </summary>
    /// <value>
    // A string containing one or more role names, separated by commas.
    // The authenticated principal must be a member of AT LEAST ONE of the specified roles.
    /// </value>
    /// <remarks>
    /// Provides a standard Role-Based Access Control (RBAC) mechanism.
    /// This is the least granular check and is typically evaluated after Policy and Permissions.
    /// </remarks>
    public string Roles { get; set; } = string.Empty;
}
