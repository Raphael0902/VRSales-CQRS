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
using StorIA.Core.Domain.Attributes;
using StorIA.Core.Domain.Entities.Aggregates;

namespace StorIA.Core.Domain.Entities
{
    /// <summary>
    /// Represents an identity principal within a specific tenant context.
    /// </summary>
    /// <remarks>
    /// The <see cref="User"/> entity serves as the root for authentication and authorization.
    /// It supports both local password-based authentication and federated identity (SAML/OIDC).
    /// Critical PII fields like <see cref="Email"/> are subject to application-level encryption.
    /// </remarks>
    public class User : BaseEntity
    {
        /// <summary>
        /// Gets the identifier of the tenant to which this user belongs.
        /// </summary>
        /// <value>
        /// A valid GUID referencing an existing <see cref="StorIA.Core.Domain.Entities.Aggregates.Tenant"/>.
        /// </value>
        public Guid TenantId { get; private set; }

        /// <summary>
        /// Gets the navigation property for the associated Tenant.
        /// </summary>
        public virtual Tenant Tenant { get; private set; }

        /// <summary>
        /// Gets the user's full display name.
        /// </summary>
        /// <value>
        /// A non-empty string representing the user's real name.
        /// </value>
        public string FullName { get; private set; }

        /// <summary>
        /// Gets the user's email address, which serves as the unique login identifier within the tenant.
        /// </summary>
        /// <remarks>
        /// This property is encrypted at rest using the key identified by the "PII" classification.
        /// </remarks>
        [Encryptable("PII")]
        public string Email { get; private set; }

        /// <summary>
        /// Gets the salted and hashed password for local authentication.
        /// </summary>
        /// <remarks>
        /// For federated users, this may contain a sentinel value.
        /// Never exposes the raw password.
        /// </remarks>
        public string PasswordHash { get; private set; }

        /// <summary>
        /// Gets the collection of active and revoked refresh tokens.
        /// </summary>
        public virtual ICollection<RefreshToken> RefreshTokens { get; private set; } = new List<RefreshToken>();

        /// <summary>
        /// Gets the roles assigned to this user, defining their coarse-grained permissions.
        /// </summary>
        public virtual ICollection<Role> Roles { get; private set; } = new List<Role>();

        /// <summary>
        /// Gets user-specific permission overrides (grants or denials) that take precedence over role-based permissions.
        /// </summary>
        public virtual ICollection<UserPermission> CustomPermissions { get; private set; } = new List<UserPermission>();

        /// <summary>
        /// Gets a value indicating whether the user is permitted to authenticate.
        /// </summary>
        public bool IsActive { get; private set; }

        /// <summary>
        /// Gets the UTC timestamp of user creation.
        /// </summary>
        public DateTime CreatedAt { get; private set; }

        /// <summary>
        /// Gets the UTC timestamp of the last profile modification.
        /// </summary>
        public DateTime? UpdatedAt { get; private set; }

        /// <summary>
        /// Gets the unique subject identifier from an external Identity Provider (IdP).
        /// </summary>
        /// <remarks>
        /// Only populated for users authenticated via OIDC or SAML.
        /// </remarks>
        public string? ExternalId { get; private set; }

        /// <summary>
        /// Gets the protocol type used for external authentication (e.g., "OIDC", "SAML").
        /// </summary>
        public string? AuthenticationType { get; private set; }

        /// <summary>
        /// Private constructor for ORM materialization.
        /// </summary>
        private User()
        {
            Tenant = null!;
            FullName = string.Empty;
            Email = string.Empty;
            PasswordHash = string.Empty;
        }

        /// <summary>
        /// Creates a new local user within a specific tenant.
        /// </summary>
        /// <param name="fullName">The user's display name.</param>
        /// <param name="email">The user's email address. Must be valid format.</param>
        /// <param name="tenantId">The target tenant identifier.</param>
        /// <exception cref="ArgumentException">Thrown if email format is invalid or required fields are missing.</exception>
        public User(string fullName, string email, Guid tenantId) : this()
        {
            Id = Guid.NewGuid();
            FullName = fullName;
            TenantId = tenantId;
            IsActive = true; // New users are active by default
            CreatedAt = DateTime.UtcNow;

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("User's email is invalid.");

            Email = email.ToLowerInvariant();
            Validate();
        }

        /// <summary>
        /// Updates the user's core profile information.
        /// </summary>
        /// <param name="fullName">The new display name.</param>
        /// <param name="email">The new email address.</param>
        /// <exception cref="ArgumentException">Thrown if the new email is invalid.</exception>
        public void UpdateDetails(string fullName, string email)
        {
            FullName = fullName;

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("User's email is invalid.");

            Email = email.ToLowerInvariant();
            UpdatedAt = DateTime.UtcNow;

            Validate();
        }

        /// <summary>
        /// Sets a new password hash for local authentication.
        /// </summary>
        /// <param name="passwordHash">The pre-hashed password string.</param>
        public void SetPassword(string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(passwordHash))
            {
                throw new ArgumentException("Password hash cannot be empty.", nameof(passwordHash));
            }
            PasswordHash = passwordHash;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Revokes the user's access to the system.
        /// </summary>
        public void Deactivate()
        {
            IsActive = false;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Restores the user's access to the system.
        /// </summary>
        public void Activate()
        {
            IsActive = true;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Enforces internal consistency rules for the User entity.
        /// </summary>
        private void Validate()
        {
            if (string.IsNullOrWhiteSpace(FullName))
                throw new ArgumentException("User's full name cannot be empty.");
            if (string.IsNullOrWhiteSpace(Email) || !Email.Contains("@"))
                throw new ArgumentException("User's email is invalid.");
        }

        /// <summary>
        /// Factory method to create a user provisioned from an external Identity Provider.
        /// </summary>
        /// <param name="fullName">User's name from IdP.</param>
        /// <param name="email">User's email from IdP.</param>
        /// <param name="tenantId">Target tenant.</param>
        /// <param name="externalId">The 'sub' claim or equivalent unique ID.</param>
        /// <param name="authenticationType">The protocol used (e.g., "SAML").</param>
        /// <returns>A new, active <see cref="User"/> instance configured for federated login.</returns>
        public static User CreateFederatedUser(string fullName, string email, Guid tenantId, string externalId, string authenticationType)
        {
            var user = new User(fullName, email, tenantId)
            {
                ExternalId = externalId,
                AuthenticationType = authenticationType,
                PasswordHash = "FEDERATED_LOGIN" // Sentinel value
            };
            return user;
        }

        /// <summary>
        /// Updates profile information for a federated user, synchronizing with the IdP.
        /// </summary>
        public void UpdateFederatedUser(string fullName, string email)
        {
            UpdateDetails(fullName, email);
        }
    }
}
