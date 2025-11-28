/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StorIA.Core.Application.Features.HRM.Payroll.Commands;
using StorIA.Core.Application.Features.HRM.Payroll.Queries;
using StorIA.Infrastructure.Security;

using StorIA.Core.Domain.ReadModels;

namespace StorIA.Api.Controllers.v1
{
    /// <summary>
    /// Controller for managing payroll processing cycles.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Handles the initiation, calculation, and review of payroll runs.
    /// </para>
    /// </remarks>
    [ApiController]
    [Authorize]
    [Route("api/v1/hrm/payroll")]
    public class PayrollController : ControllerBase
    {
        private readonly IMediator _mediator;

        /// <summary>
        /// Initializes a new instance of the <see cref="PayrollController"/> class.
        /// </summary>
        /// <param name="mediator">The MediatR instance.</param>
        public PayrollController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Initiates a new payroll run for a specific pay period.
        /// </summary>
        /// <remarks>
        /// <para>
        /// This starts an asynchronous process (often a workflow) to calculate gross pay, taxes, and net pay for all eligible employees.
        /// </para>
        /// </remarks>
        /// <param name="command">The payroll run parameters (period start, end, payment date).</param>
        /// <returns>The ID of the new payroll run.</returns>
        [HttpPost("runs")]
        [ProducesResponseType(typeof(Guid), 201)]
        [HasPermission("hrm:payroll:create")]
        public async Task<IActionResult> InitiatePayrollRun([FromBody] InitiatePayrollRunCommand command)
        {
            var payrollRunId = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetPayrollRun), new { id = payrollRunId }, new { id = payrollRunId });
        }

        /// <summary>
        /// Retrieves the details and status of a specific payroll run.
        /// </summary>
        /// <param name="id">The payroll run ID.</param>
        /// <returns>The payroll run details.</returns>
        [HttpGet("runs/{id}")]
        [ProducesResponseType(typeof(PayrollRunReadModel), 200)]
        [HasPermission("hrm:payroll:read")]
        public async Task<IActionResult> GetPayrollRun(Guid id)
        {
            var query = new GetPayrollRunQuery { PayrollRunId = id };
            var result = await _mediator.Send(query);
            return result != null ? Ok(result) : NotFound();
        }
    }
}
