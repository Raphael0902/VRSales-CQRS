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
using System.Security.Claims;

namespace StorIA.Core.Application.DTOs.Audit
{
    /// <summary>
    /// Represents a fully enriched audit event, containing the original domain event data
    /// plus extensive contextual metadata. This is the final object that gets persisted
    /// to the audit log data store.
    /// </summary>
    /// <remarks>
    /// This DTO is created by the audit pipeline. The pipeline takes a raw domain event,
    /// combines it with contextual information from the user's principal and the HTTP request
    /// (if available), and maps it to this rich format. Storing this denormalized, enriched
    /// data makes querying the audit log much more efficient, as it avoids the need for
    /// complex joins at read time.
    /// </remarks>
    public class EnrichedAuditEvent
    {
        /// <summary>Gets or sets the unique identifier of the event.</summary>
        public Guid EventId { get; set; }

        /// <summary>Gets or sets the type name of the original domain event.</summary>
        public string EventType { get; set; } = string.Empty;

        /// <summary>Gets or sets the serialized JSON body of the original domain event.</summary>
        public string EventBody { get; set; } = string.Empty;

        /// <summary>Gets or sets the timestamp of when the event originally occurred.</summary>
        public DateTime OccurredOn { get; set; }

        /// <summary>Gets or sets the ID of the user who initiated the event.</summary>
        public Guid? UserId { get; set; }

        /// <summary>Gets or sets a collection of claims from the user's security principal at the time of the event.</summary>
        public IEnumerable<Claim> UserClaims { get; set; } = new List<Claim>();

        /// <summary>Gets or sets the IP address of the client that initiated the request.</summary>
        public string IpAddress { get; set; } = string.Empty;

        /// <summary>Gets or sets the User-Agent string from the client.</summary>
        public string UserAgent { get; set; } = string.Empty;

        /// <summary>Gets or sets a correlation ID that links this event to a broader operation or request.</summary>
        public Guid CorrelationId { get; set; }
    }
}
