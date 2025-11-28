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
using System.Threading.Tasks;

using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using StorIA.Core.Application.Features.Workflows.Queries;
using StorIA.Core.Application.Commands;
using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Application.Queries;

namespace StorIA.API.Controllers
{
    /// <summary>
    /// Controller for managing BPMN workflow definitions and instances.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Integrates with the Zeebe workflow engine to deploy process definitions and start process instances.
    /// </para>
    /// </remarks>
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/workflows")]
    [Authorize]
    public class WorkflowsController : ControllerBase
    {
        private readonly IMediator _mediator;

        /// <summary>
        /// Initializes a new instance of the <see cref="WorkflowsController"/> class.
        /// </summary>
        /// <param name="mediator">The MediatR instance.</param>
        public WorkflowsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Creates and deploys a new workflow definition.
        /// </summary>
        /// <param name="request">The workflow definition (BPMN XML).</param>
        /// <returns>The ID of the created workflow.</returns>
        [HttpPost]
        [ProducesResponseType(typeof(Guid), 201)]
        public async Task<IActionResult> CreateWorkflow([FromBody] CreateWorkflowRequestDto request)
        {
            var command = new CreateWorkflowCommand(request.Name, request.TriggerEvent, request.BpmnDefinition, request.IsActive);
            var workflowId = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetWorkflowById), new { id = workflowId, version = "1.0" }, new { id = workflowId });
        }

        /// <summary>
        /// Retrieves a workflow definition by its ID.
        /// </summary>
        /// <param name="id">The workflow ID.</param>
        /// <returns>The workflow details.</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(WorkflowDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetWorkflowById(Guid id)
        {
            var query = new GetWorkflowByIdQuery(id);
            var workflow = await _mediator.Send(query);
            return workflow != null ? Ok(workflow) : NotFound();
        }

        /// <summary>
        /// Updates an existing workflow definition (creates a new version).
        /// </summary>
        /// <param name="id">The workflow ID.</param>
        /// <param name="request">The updated definition.</param>
        /// <returns>No Content.</returns>
        [HttpPut("{id}")]
        [ProducesResponseType(204)]
        public async Task<IActionResult> UpdateWorkflow(Guid id, [FromBody] UpdateWorkflowRequestDto request)
        {
            var command = new UpdateWorkflowCommand(id, request.Name, request.TriggerEvent, request.BpmnDefinition, request.IsActive);
            await _mediator.Send(command);
            return NoContent();
        }

        /// <summary>
        /// Starts a new instance of a deployed workflow.
        /// </summary>
        /// <param name="id">The workflow definition ID.</param>
        /// <param name="variables">Initial variables to pass to the process.</param>
        /// <returns>The process instance ID.</returns>
        [HttpPost("{id}/instances")]
        [ProducesResponseType(typeof(string), 202)]
        public async Task<IActionResult> StartWorkflowInstance(Guid id, [FromBody] Dictionary<string, object> variables)
        {
            var command = new StartWorkflowInstanceCommand(id, variables);
            var instanceId = await _mediator.Send(command);
            return Accepted(new { instanceId });
        }

        /// <summary>
        /// Retrieves the status of a specific workflow instance.
        /// </summary>
        /// <param name="instanceId">The process instance ID.</param>
        /// <returns>The instance status.</returns>
        [HttpGet("instances/{instanceId}")]
        [ProducesResponseType(typeof(ZeebeProcessInstanceDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetWorkflowInstance(string instanceId)
        {
            var query = new GetWorkflowInstanceQuery { ProcessInstanceId = instanceId };
            var instance = await _mediator.Send(query);
            return instance != null ? Ok(instance) : NotFound();
        }
    }
}
