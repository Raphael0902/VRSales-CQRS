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

namespace StorIA.Core.Domain.Entities
{
    /// <summary>
    /// Maps external identity provider claims to local user properties.
    /// </summary>
    public class AttributeMapping : BaseEntity
    {
        /// <summary>
        /// Foreign key referencing the Identity Provider configuration.
        /// </summary>
        public Guid IdentityProviderId { get; private set; }

        /// <summary>
        /// The claim type from the external provider (e.g., "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress").
        /// </summary>
        public string SourceClaim { get; private set; }

        /// <summary>
        /// The property name on the local <see cref="User"/> entity to map to (e.g., "Email").
        /// </summary>
        public string TargetProperty { get; private set; }

        /// <summary>
        /// Private constructor for ORM.
        /// </summary>
        private AttributeMapping()
        {
            SourceClaim = string.Empty;
            TargetProperty = string.Empty;
        }

        /// <summary>
        /// Creates a new attribute mapping.
        /// </summary>
        public static AttributeMapping Create(Guid identityProviderId, string sourceClaim, string targetProperty)
        {
            var mapping = new AttributeMapping
            {
                Id = Guid.NewGuid(),
                IdentityProviderId = identityProviderId,
                SourceClaim = sourceClaim,
                TargetProperty = targetProperty
            };

            return mapping;
        }
    }
}
