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
using System.Threading.Tasks;

using MediatR;

using StorIA.Core.Application.Common.Interfaces;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;
using StorIA.Core.Domain.Events;

namespace StorIA.Core.Infrastructure.Services
{
    /// <summary>
    /// Implements the logic for creating or updating local user accounts based on external identity claims.
    /// Supports Just-In-Time (JIT) provisioning for federated authentication (SAML, OIDC).
    /// </summary>
    public class UserProvisioningService : IUserProvisioningService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAttributeMappingRepository _attributeMappingRepository;
        private readonly IPublisher _mediator;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserProvisioningService"/>.
        /// </summary>
        /// <param name="unitOfWork">Access to the persistence context.</param>
        /// <param name="attributeMappingRepository">Repository to retrieve claim-to-attribute mappings.</param>
        /// <param name="mediator">Mediator for publishing domain events.</param>
        public UserProvisioningService(IUnitOfWork unitOfWork, IAttributeMappingRepository attributeMappingRepository, IPublisher mediator)
        {
            _unitOfWork = unitOfWork;
            _attributeMappingRepository = attributeMappingRepository;
            _mediator = mediator;
        }

        /// <summary>
        /// Provisions a user account based on the provided claims and identity provider configuration.
        /// </summary>
        /// <param name="identityProviderId">The ID of the IdP that authenticated the user.</param>
        /// <param name="claims">The collection of claims received from the IdP.</param>
        /// <returns>The created or updated <see cref="User"/> entity.</returns>
        /// <exception cref="ArgumentException">Thrown if required claims or mappings are missing.</exception>
        /// <remarks>
        /// <para>
        /// <b>Behavior:</b>
        /// <list type="bullet">
        /// <item>Checks if a user with the given <c>ExternalId</c> already exists.</item>
        /// <item>If exists: Updates the user's mutable attributes (Name, Email) based on current claims.</item>
        /// <item>If new: Creates a new user entity and publishes a <see cref="UserProvisionedEvent"/>.</item>
        /// </list>
        /// </para>
        /// </remarks>
        public async Task<User> ProvisionUserAsync(Guid identityProviderId, IEnumerable<Claim> claims)
        {
            // Extract the stable identifier from the external provider
            var externalId = claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(externalId))
            {
                throw new ArgumentException("External identifier claim (NameIdentifier) is missing from the provided claims.");
            }

            // Check for existing user
            var user = await _unitOfWork.Users.FirstOrDefaultAsync(u => u.ExternalId == externalId && u.AuthenticationType == "SAML");

            // Retrieve mappings to translate IdP-specific claim names to internal User properties
            var mappings = await _attributeMappingRepository.GetMappingsForProviderAsync(identityProviderId);

            // Map attributes
            var fullName = GetClaimValue(claims, mappings, "FullName");
            var email = GetClaimValue(claims, mappings, "Email");

            if (user == null)
            {
                // Create new user
                user = User.CreateFederatedUser(fullName, email, Guid.NewGuid(), externalId, "SAML");
                await _unitOfWork.Users.AddAsync(user);

                // Publish event to trigger side effects (e.g., welcome email, audit log)
                await _mediator.Publish(new UserProvisionedEvent(user, identityProviderId));
            }
            else
            {
                // Update existing user details (Sync profile)
                user.UpdateFederatedUser(fullName, email);
            }

            // Persist changes
            await _unitOfWork.CompleteAsync();
            return user;
        }

        /// <summary>
        /// Helper to extract a mapped value from the claims collection.
        /// </summary>
        /// <param name="claims">The user's claims.</param>
        /// <param name="mappings">The configured attribute mappings.</param>
        /// <param name="targetProperty">The internal property name to resolve.</param>
        /// <returns>The claim value.</returns>
        /// <exception cref="ArgumentException">Thrown if the mapping is missing or the claim is not found.</exception>
        private string GetClaimValue(IEnumerable<Claim> claims, IEnumerable<AttributeMapping> mappings, string targetProperty)
        {
            var mapping = mappings.FirstOrDefault(m => m.TargetProperty == targetProperty);
            if (mapping == null)
            {
                throw new ArgumentException($"No mapping found for target user property '{targetProperty}'. Configuration error.");
            }

            var claim = claims.FirstOrDefault(c => c.Type == mapping.SourceClaim);
            return claim?.Value ?? throw new ArgumentException($"Required claim '{mapping.SourceClaim}' not found in the provided identity token.");
        }
    }
}
