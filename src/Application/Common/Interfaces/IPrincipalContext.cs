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

namespace StorIA.Core.Application.Common.Interfaces;

/// <summary>
/// Defines an abstraction for accessing and manipulating the current <see cref="ClaimsPrincipal"/>
/// within the application's current execution context.
/// </summary>
/// <remarks>
/// This interface is a critical abstraction for decoupling application logic from the host environment.
/// It allows services to access user identity information without a direct dependency on <c>HttpContext</c>,
/// which is only available in web request threads.
///
/// **Implementations:**
/// -   **HttpPrincipalContext:** For web applications, this implementation would typically wrap
///     <c>IHttpContextAccessor</c> to retrieve the principal from the current HTTP request.
/// -   **ScopedPrincipalContext:** For background jobs or message consumers, this implementation could use
///     <c>AsyncLocal&lt;T&gt;</c> to maintain a principal within a specific asynchronous control flow,
///     allowing for consistent identity propagation even outside of a web request.
/// </remarks>
public interface IPrincipalContext
{
    /// <summary>
    /// Gets the current <see cref="ClaimsPrincipal"/> for the active execution context.
    /// </summary>
    /// <value>
    /// The current <see cref="ClaimsPrincipal"/>, or <c>null</c> if the context is unauthenticated.
    /// </value>
    ClaimsPrincipal? Principal { get; }

    /// <summary>
    /// Sets a claim on the current principal. This is an advanced feature for scenarios where the
    /// application needs to temporarily elevate or modify the principal's claims during a unit of work.
    /// </summary>
    /// <param name="type">The claim type (e.g., a URI from <see cref="ClaimTypes"/>).</param>
    /// <param name="value">The value of the claim.</param>
    /// <remarks>
    /// This method should be used with caution as it mutates the identity for the current scope.
    /// It is useful in scenarios like Just-In-Time (JIT) provisioning where a temporary principal
    /// is created and then enriched with claims before being fully processed.
    /// The lifetime of the added claim is tied to the lifetime of the current context (e.g., the HTTP request).
    /// </remarks>
    /// <exception cref="System.InvalidOperationException">
    /// Thrown if there is no active <see cref="ClaimsPrincipal"/> in the current context to modify.
    /// </exception>
    void SetClaim(string type, string value);
}
