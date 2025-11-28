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

using System.Security.Claims;

using Microsoft.AspNetCore.Http;

using StorIA.Core.Application.Common.Interfaces;

namespace StorIA.Infrastructure.Services;

/// <summary>
/// Provides access to the current security principal via the ASP.NET Core <see cref="IHttpContextAccessor"/>.
/// Intended for use within the context of an HTTP request.
/// </summary>
public class HttpPrincipalContext : IPrincipalContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    /// <summary>
    /// Initializes a new instance of the <see cref="HttpPrincipalContext"/>.
    /// </summary>
    /// <param name="httpContextAccessor">The accessor for the current HTTP context.</param>
    public HttpPrincipalContext(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    /// <summary>
    /// Gets the current <see cref="ClaimsPrincipal"/> from the HttpContext.
    /// </summary>
    /// <returns>
    /// The user principal if the request is authenticated; otherwise, null or an unauthenticated principal.
    /// </returns>
    public ClaimsPrincipal? Principal => _httpContextAccessor.HttpContext?.User;

    /// <summary>
    /// Adds a claim to the current principal's identity.
    /// </summary>
    /// <param name="type">The claim type.</param>
    /// <param name="value">The claim value.</param>
    /// <remarks>
    /// This method modifies the current HttpContext's user identity.
    /// These changes are transient and last only for the duration of the request.
    /// </remarks>
    public void SetClaim(string type, string value)
    {
        var principal = Principal;
        if (principal?.Identity is ClaimsIdentity identity)
        {
            identity.AddClaim(new Claim(type, value));
        }
    }
}
