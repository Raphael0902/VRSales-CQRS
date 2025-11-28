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
using System.Threading.Tasks;

using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using StorIA.Core.Application.Features.Audit.Queries;

namespace StorIA.API.Controllers;

/// <summary>
/// Controller for querying the system audit trails.
/// </summary>
/// <remarks>
/// <para>
/// This controller provides read-only access to the centralized audit log.
/// Access is protected by the 'read:audit' policy, ensuring only auditors or admins can view logs.
/// </para>
/// </remarks>
[ApiController]
[Route("api/v1/audit")]
[Authorize(Policy = "read:audit")]
public class AuditController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>
    /// Initializes a new instance of the <see cref="AuditController"/> class.
    /// </summary>
    /// <param name="mediator">The MediatR instance.</param>
    public AuditController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Retrieves audit logs based on filtering criteria.
    /// </summary>
    /// <param name="query">The search parameters (date range, user, resource, etc.).</param>
    /// <returns>A list of audit log entries.</returns>
    [HttpGet]
    public async Task<IActionResult> GetAuditLogs([FromQuery] GetAuditLogsQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}
