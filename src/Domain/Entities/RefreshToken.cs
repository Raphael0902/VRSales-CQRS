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
namespace StorIA.Core.Domain.Entities
{
    /// <summary>
    /// Represents a persistent token used to renew user sessions.
    /// </summary>
    /// <remarks>
    /// Implements the "Refresh Token" flow in OAuth 2.0.
    /// Critical for maintaining long-lived sessions securely without exposing credentials.
    /// Must be stored securely and associated with a specific user.
    /// </remarks>
    public class RefreshToken
    {
        /// <summary>
        /// Gets the high-entropy token string. Serves as the unique lookup key.
        /// </summary>
        /// <value>
        /// A cryptographically strong random string.
        /// </value>
        public string Token { get; private set; }

        /// <summary>
        /// Gets the identifier of the owner user.
        /// </summary>
        public Guid UserId { get; private set; }

        /// <summary>
        /// Gets the navigation property to the owner user.
        /// </summary>
        public virtual User User { get; private set; }

        /// <summary>
        /// Gets the exact UTC time when this token becomes invalid.
        /// </summary>
        public DateTime ExpiryDate { get; private set; }

        /// <summary>
        /// Gets a value indicating whether this specific token has been explicitly invalidated.
        /// </summary>
        /// <remarks>
        /// Used for "Reuse Detection" security policies. If a revoked token is used,
        /// the system should invalidate the entire token family.
        /// </remarks>
        public bool IsRevoked { get; private set; }

        /// <summary>
        /// Gets a value indicating whether the token is valid for use.
        /// </summary>
        /// <value>
        /// True if not revoked and not expired; otherwise, false.
        /// </value>
        public bool IsActive => !IsRevoked && ExpiryDate > DateTime.UtcNow;

        /// <summary>
        /// Private constructor for ORM.
        /// </summary>
        private RefreshToken()
        {
            Token = string.Empty;
            User = null!;
        }

        /// <summary>
        /// Generates a new refresh token record.
        /// </summary>
        /// <param name="token">The pre-generated secure string.</param>
        /// <param name="userId">The owner user.</param>
        /// <param name="expiryDate">The expiration timestamp.</param>
        public RefreshToken(string token, Guid userId, DateTime expiryDate) : this()
        {
            Token = token;
            UserId = userId;
            ExpiryDate = expiryDate;
            IsRevoked = false;
        }

        /// <summary>
        /// Permanently invalidates this token.
        /// </summary>
        /// <remarks>
        /// This operation is irreversible.
        /// </remarks>
        public void Revoke()
        {
            IsRevoked = true;
        }
    }
}
