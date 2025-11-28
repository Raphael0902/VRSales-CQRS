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

using MediatR;

using StorIA.Core.Application.DTOs.Audit;

namespace StorIA.Core.Application.Features.Audit.Queries;

/// <summary>
/// Represents a query to retrieve a paginated and filterable list of audit logs.
/// </summary>
/// <remarks>
/// This query provides a comprehensive set of parameters for searching and browsing the audit trail.
/// The handler for this query is responsible for translating these parameters into a query for the
/// underlying audit log data store and returning a list of <see cref="AuditLogDto"/>.
/// </remarks>
public class GetAuditLogsQuery : IRequest<IEnumerable<AuditLogDto>>
{
    /// <summary>Gets or sets the start date for the time range filter (inclusive).</summary>
    public DateTime? StartDate { get; set; }

    /// <summary>Gets or sets the end date for the time range filter (inclusive).</summary>
    public DateTime? EndDate { get; set; }

    /// <summary>Gets or sets an optional filter to find logs created by a specific user ID.</summary>
    public string? UserId { get; set; }

    /// <summary>Gets or sets an optional filter for a specific event type.</summary>
    public string? EventType { get; set; }

    /// <summary>Gets or sets the page number of the result set. Defaults to 1.</summary>
    public int Page { get; set; } = 1;

    /// <summary>Gets or sets the number of records per page. Defaults to 25.</summary>
    public int PageSize { get; set; } = 25;

    /// <summary>Gets or sets the sort order for the results (e.g., "asc" or "desc" on the timestamp).</summary>
    public string? SortOrder { get; set; }
}
