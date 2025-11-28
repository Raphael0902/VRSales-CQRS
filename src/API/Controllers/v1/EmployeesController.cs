/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StorIA.Core.Application.Features.HRM.Employees.Commands;
using StorIA.Core.Application.Features.HRM.Employees.Queries;
using StorIA.Infrastructure.Security;

using StorIA.Core.Domain.ReadModels;

namespace StorIA.Api.Controllers.v1
{
    /// <summary>
    /// Controller for managing employee records within the HRM module.
    /// </summary>
    [ApiController]
    [Authorize]
    [Route("api/v1/hrm/employees")]
    public class EmployeesController : ControllerBase
    {
        private readonly IMediator _mediator;

        /// <summary>
        /// Initializes a new instance of the <see cref="EmployeesController"/> class.
        /// </summary>
        /// <param name="mediator">The MediatR instance.</param>
        public EmployeesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Registers a new employee (Hiring process).
        /// </summary>
        /// <param name="command">The employee details (personal info, contract terms).</param>
        /// <returns>The ID of the new employee.</returns>
        [HttpPost]
        [ProducesResponseType(typeof(Guid), 201)]
        [HasPermission("hrm:employees:create")]
        public async Task<IActionResult> HireEmployee([FromBody] HireEmployeeCommand command)
        {
            var employeeId = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetEmployeeProfile), new { id = employeeId }, new { id = employeeId });
        }

        /// <summary>
        /// Retrieves the full profile of a specific employee.
        /// </summary>
        /// <param name="id">The employee ID.</param>
        /// <returns>The employee profile data.</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(EmployeeReadModel), 200)]
        [HasPermission("hrm:employees:read")]
        public async Task<IActionResult> GetEmployeeProfile(Guid id)
        {
            var query = new GetEmployeeProfileQuery { EmployeeId = id };
            var result = await _mediator.Send(query);
            return result != null ? Ok(result) : NotFound();
        }
    }
}
