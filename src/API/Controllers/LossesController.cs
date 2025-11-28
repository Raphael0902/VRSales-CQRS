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
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Features.Losses.Commands;
using StorIA.Core.Application.Features.Losses.Queries;
using StorIA.Infrastructure.Security;

namespace StorIA.Api.Controllers;

/// <summary>
/// Controller for managing loss reports (e.g., inventory spoilage, theft, damage).
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/losses")]
[Authorize]
public class LossesController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>
    /// Initializes a new instance of the <see cref="LossesController"/> class.
    /// </summary>
    /// <param name="mediator">The MediatR instance.</param>
    public LossesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// DTO for reporting a new loss.
    /// </summary>
    public record ReportLossRequest(
        Guid TenantId,
        string Description,
        decimal Amount,
        DateTime DateOfLoss,
        Guid ReportedBy
    );

    /// <summary>
    /// Reports a financial or inventory loss.
    /// </summary>
    /// <param name="request">The loss details.</param>
    /// <returns>The ID of the registered loss.</returns>
    [HttpPost]
    [HasPermission("losses.write")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ReportLoss([FromBody] ReportLossRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var command = new ReportLossCommand(
            request.TenantId,
            request.Description,
            request.Amount,
            request.DateOfLoss,
            request.ReportedBy
        );

        var lossId = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetLossById), new { id = lossId }, lossId);
    }

    /// <summary>
    /// Retrieves details of a reported loss.
    /// </summary>
    /// <param name="id">The loss ID.</param>
    /// <returns>The loss record.</returns>
    [HttpGet("{id:guid}")]
    [HasPermission("losses.read")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetLossById(Guid id)
    {
        var query = new GetLossByIdQuery(id);
        var result = await _mediator.Send(query);

        return result != null ? Ok(result) : NotFound();
    }

    /// <summary>
    /// Retrieves the audit history and status changes for a specific loss report.
    /// </summary>
    /// <param name="id">The loss ID.</param>
    /// <returns>The history of the loss record.</returns>
    [HttpGet("{id:guid}/history")]
    [HasPermission("losses.read.history")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetLossHistory(Guid id)
    {
        var query = new GetLossHistoryQuery(id);
        var result = await _mediator.Send(query);

        return result != null ? Ok(result) : NotFound();
    }

    /// <summary>
    /// DTO for validating a loss report.
    /// </summary>
    public record ValidateLossRequest(
        Guid ValidatorId,
        string Justification
    );

    /// <summary>
    /// Validates or approves a reported loss.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Usually performed by a manager or auditor to confirm the loss is legitimate.
    /// </para>
    /// </remarks>
    /// <param name="id">The loss ID.</param>
    /// <param name="request">Validation details.</param>
    /// <returns>No Content.</returns>
    [HttpPost("{id:guid}/validate")]
    [HasPermission("losses.validate")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ValidateLoss(Guid id, [FromBody] ValidateLossRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var command = new ValidateLossCommand(
            id,
            request.ValidatorId,
            request.Justification
        );

        await _mediator.Send(command);
        return NoContent();
    }

    /// <summary>
    /// Retrieves a paginated list of reported losses.
    /// </summary>
    /// <param name="pageNumber">Page number.</param>
    /// <param name="pageSize">Items per page.</param>
    /// <returns>A paginated list of losses.</returns>
    [HttpGet]
    [HasPermission("losses.read")]
    [ProducesResponseType(typeof(PagedResult<LossDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetLosses([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
    {
        var query = new GetLossesQuery { PageNumber = pageNumber, PageSize = pageSize };
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}
