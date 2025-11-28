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
    /// Represents an immutable record of a system event for compliance and security.
    /// </summary>
    public class AuditLog : BaseEntity
    {
        /// <summary>
        /// Identifier of the user who performed the action (nullable for system actions).
        /// </summary>
        public Guid? UserId { get; set; }

        /// <summary>
        /// Identifier of the tenant context.
        /// </summary>
        public Guid? TenantId { get; set; }

        /// <summary>
        /// Name of the event (e.g., "UserLoggedIn").
        /// </summary>
        public string EventName { get; set; } = string.Empty;

        /// <summary>
        /// Source component of the event.
        /// </summary>
        public string EventSource { get; set; } = string.Empty;

        /// <summary>
        /// Type of resource affected.
        /// </summary>
        public string ResourceType { get; set; } = string.Empty;

        /// <summary>
        /// Identifier of the specific resource affected.
        /// </summary>
        public string ResourceId { get; set; } = string.Empty;

        /// <summary>
        /// Time the event occurred.
        /// </summary>
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// Indicates if the attempted action was successful.
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// Reason for failure, if applicable.
        /// </summary>
        public string? FailureReason { get; set; }

        /// <summary>
        /// Original user ID if the action was performed via impersonation.
        /// </summary>
        public Guid? ImpersonatorUserId { get; set; }

        /// <summary>
        /// Original tenant ID if the action was performed via impersonation.
        /// </summary>
        public Guid? ImpersonatorTenantId { get; set; }

        /// <summary>
        /// IP address of the client.
        /// </summary>
        public string? IpAddress { get; set; }

        /// <summary>
        /// User agent string of the client.
        /// </summary>
        public string? UserAgent { get; set; }

        /// <summary>
        /// Additional details or serialized context.
        /// </summary>
        public string? Details { get; set; }
    }
}
