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

using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Application.Common.Services;

/// <summary>
/// Defines the contract for a service that resolves the application-specific security principal,
/// <see cref="StoriaPrincipal"/>, from the current execution context.
/// </summary>
/// <remarks>
/// This service is a key abstraction in the application's security and multi-tenancy model.
/// It is responsible for transforming the generic <see cref="ClaimsPrincipal"/> provided by the
/// authentication middleware into a rich, strongly-typed <see cref="StoriaPrincipal"/> object.
/// This object contains not just basic identity claims but also application-specific context
/// such as the Tenant ID, detailed permissions, and other attributes.
///
/// Decoupling this resolution logic into a service allows the rest of the application to operate
/// against a consistent, high-level principal object, whether the code is executing within an
/// HTTP request, a background job, or a test.
/// </remarks>
public interface IStoriaPrincipalResolver
{
    /// <summary>
    /// Gets the current authenticated <see cref="StoriaPrincipal"/>, containing enriched user,
    /// tenant, and permission information.
    /// </summary>
    /// <returns>
    /// The <see cref="StoriaPrincipal"/> for the current user. This method is expected to always
    /// return a valid principal in an authenticated context.
    /// </returns>
    /// <exception cref="System.InvalidOperationException">
    /// Thrown if this method is called in a context where no user principal is available,
    /// indicating an unauthenticated state where an authenticated one is required.
    /// </exception>
    StoriaPrincipal GetCurrentPrincipal();

    /// <summary>
    /// Gets the underlying, raw <see cref="ClaimsPrincipal"/> from the current execution context.
    /// </summary>
    /// <remarks>
    /// This method provides access to the original, untransformed principal as it was received from
    /// the authentication provider (e.g., JWT bearer middleware, OIDC handler). It is particularly
    /// useful in specialized scenarios like Just-In-Time (JIT) user provisioning, where the application
    /// needs to inspect the original claims from an external Identity Provider before the user has been
    /// fully provisioned in the local system.
    /// </remarks>
    /// <returns>The current <see cref="ClaimsPrincipal"/>, or <c>null</c> if none is available.</returns>
    ClaimsPrincipal? GetClaimsPrincipal();
}
