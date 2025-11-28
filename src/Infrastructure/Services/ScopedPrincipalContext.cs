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
using System.Threading;

using StorIA.Core.Application.Common.Interfaces;

namespace StorIA.Infrastructure.Services;

/// <summary>
/// Provides a thread-safe storage for the current security principal using <see cref="AsyncLocal{T}"/>.
/// Intended for use in background services, messaging consumers, and other non-HTTP contexts
/// where the principal must flow across async/await boundaries.
/// </summary>
/// <remarks>
/// <para>
/// <b>Context Propagation:</b>
/// <see cref="AsyncLocal{T}"/> ensures that the principal is preserved across asynchronous method calls
/// within the same logical execution flow.
/// </para>
/// <para>
/// <b>Usage:</b>
/// This service is typically scoped. However, since <see cref="AsyncLocal{T}"/> is static,
/// the <see cref="ClaimsPrincipalHolder"/> wrapper is used to manage the lifetime correctly within the DI scope.
/// </para>
/// </remarks>
public class ScopedPrincipalContext : IPrincipalContext
{
    // Static storage for the async context.
    private static readonly AsyncLocal<ClaimsPrincipalHolder> _principalHolder = new();

    /// <summary>
    /// Gets or sets the current <see cref="ClaimsPrincipal"/>.
    /// </summary>
    /// <value>
    /// Setting this value updates the context for the current async flow.
    /// Setting it to null clears the context.
    /// </value>
    public ClaimsPrincipal? Principal
    {
        get => _principalHolder.Value?.Principal;
        set
        {
            // Reset the value first to ensure clean state transition
            if (_principalHolder.Value != null)
            {
                _principalHolder.Value.Principal = null;
            }
            if (value != null)
            {
                _principalHolder.Value = new ClaimsPrincipalHolder { Principal = value };
            }
        }
    }

    /// <summary>
    /// Simple container class to wrap the principal for AsyncLocal storage.
    /// </summary>
    private class ClaimsPrincipalHolder
    {
        public ClaimsPrincipal? Principal;
    }

    /// <summary>
    /// Adds a new claim to the current principal's identity.
    /// </summary>
    /// <param name="type">The claim type (e.g., "role", "sub").</param>
    /// <param name="value">The claim value.</param>
    /// <remarks>
    /// If the current principal or identity is null, a new one is created.
    /// This method mutates the current principal.
    /// </remarks>
    public void SetClaim(string type, string value)
    {
        var principal = Principal ?? new ClaimsPrincipal();
        var identity = principal.Identity as ClaimsIdentity ?? new ClaimsIdentity();
        identity.AddClaim(new Claim(type, value));

        // Re-assign to trigger the setter logic if needed
        Principal = new ClaimsPrincipal(identity);
    }
}
