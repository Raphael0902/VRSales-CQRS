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

namespace StorIA.Core.Application.DTOs.Audit
{
    /// <summary>
    /// Represents a Data Transfer Object for a single audit log entry.
    /// </summary>
    /// <remarks>
    /// This DTO is used to transfer audit log data between the application and its clients,
    /// such as a UI for displaying audit trails or an external reporting service. It provides a
    /// structured representation of a recorded event.
    /// </remarks>
    public class AuditLogDto
    {
        /// <summary>Gets or sets the unique identifier of the audit log entry.</summary>
        public string Id { get; set; } = string.Empty;

        /// <summary>Gets or sets the ID of the user who performed the action.</summary>
        public Guid? UserId { get; set; }

        /// <summary>Gets or sets the ID of the tenant in which the action occurred.</summary>
        public Guid? TenantId { get; set; }

        /// <summary>Gets or sets the name of the event that was triggered (e.g., "ItemCreated").</summary>
        public string EventName { get; set; } = string.Empty;

        /// <summary>Gets or sets the source of the event (e.g., the service or module name).</summary>
        public string EventSource { get; set; } = string.Empty;

        /// <summary>Gets or sets the type of the resource that was affected (e.g., "Item", "Order").</summary>
        public string ResourceType { get; set; } = string.Empty;

        /// <summary>Gets or sets the unique identifier of the affected resource.</summary>
        public string ResourceId { get; set; } = string.Empty;

        /// <summary>Gets or sets the timestamp of when the event occurred.</summary>
        public DateTime Timestamp { get; set; }

        /// <summary>Gets or sets a value indicating whether the operation was successful.</summary>
        public bool IsSuccess { get; set; }

        /// <summary>Gets or sets the reason for failure if the operation was not successful.</summary>
        public string? FailureReason { get; set; }

        /// <summary>Gets or sets the ID of the user who was being impersonated, if any.</summary>
        public Guid? ImpersonatorUserId { get; set; }

        /// <summary>Gets or sets the ID of the tenant that was being impersonated, if any.</summary>
        public Guid? ImpersonatorTenantId { get; set; }

        /// <summary>Gets or sets the IP address from which the request originated.</summary>
        public string? IpAddress { get; set; }

        /// <summary>Gets or sets the User-Agent string of the client that made the request.</summary>
        public string? UserAgent { get; set; }

        /// <summary>Gets or sets a serialized JSON string containing detailed, event-specific data.</summary>
        public string? Details { get; set; }
    }
}
