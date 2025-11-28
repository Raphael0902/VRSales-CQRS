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

using MediatR;

namespace StorIA.Core.Application.Features.AttributeMapping.Commands
{
    /// <summary>
    /// Represents a command to create a new attribute mapping between an external
    /// Identity Provider (IdP) claim and a local user property.
    /// </summary>
    /// <remarks>
    /// This command is used during Just-In-Time (JIT) user provisioning. It defines a rule
    /// for how to translate a claim from a SAML or OIDC token (e.g., 'given_name') into a
    /// property on the local user object (e.g., 'FirstName').
    /// </remarks>
    public class CreateAttributeMappingCommand : IRequest<Guid>
    {
        /// <summary>
        /// Gets or sets the ID of the Identity Provider this mapping belongs to.
        /// </summary>
        public Guid IdentityProviderId { get; set; }

        /// <summary>
        /// Gets or sets the name of the claim from the external IdP (the source).
        /// </summary>
        public string SourceClaim { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the name of the property on the local user object (the target).
        /// </summary>
        public string TargetProperty { get; set; } = string.Empty;
    }
}
