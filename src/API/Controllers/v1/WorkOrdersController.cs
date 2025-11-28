/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StorIA.Core.Application.Features.Manufacturing.WorkOrders.Commands;
using StorIA.Core.Application.Features.Manufacturing.WorkOrders.Queries;
using StorIA.Infrastructure.Security;

using StorIA.Core.Domain.ReadModels;

namespace StorIA.Api.Controllers.v1
{
    /// <summary>
    /// Controller for managing Manufacturing Work Orders.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Handles the lifecycle of production orders: creation, material allocation, consumption, and finished goods production.
    /// </para>
    /// </remarks>
    [ApiController]
    [Authorize]
    [Route("api/v1/manufacturing/work-orders")]
    public class WorkOrdersController : ControllerBase
    {
        private readonly IMediator _mediator;

        /// <summary>
        /// Initializes a new instance of the <see cref="WorkOrdersController"/> class.
        /// </summary>
        /// <param name="mediator">The MediatR instance.</param>
        public WorkOrdersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Creates a new Work Order for production.
        /// </summary>
        /// <param name="command">The work order details (product, quantity, due date).</param>
        /// <returns>The ID of the created Work Order.</returns>
        [HttpPost]
        [ProducesResponseType(typeof(Guid), 201)]
        [HasPermission("manufacturing:workorders:create")]
        public async Task<IActionResult> CreateWorkOrder([FromBody] CreateWorkOrderCommand command)
        {
            var workOrderId = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetWorkOrderStatus), new { id = workOrderId }, new { id = workOrderId });
        }

        /// <summary>
        /// Retrieves the current status and details of a Work Order.
        /// </summary>
        /// <param name="id">The Work Order ID.</param>
        /// <returns>The work order details.</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(WorkOrderReadModel), 200)]
        [HasPermission("manufacturing:workorders:read")]
        public async Task<IActionResult> GetWorkOrderStatus(Guid id)
        {
            var query = new GetWorkOrderStatusQuery { WorkOrderId = id };
            var result = await _mediator.Send(query);
            return result != null ? Ok(result) : NotFound();
        }

        /// <summary>
        /// Allocates raw materials from inventory to a planned Work Order.
        /// </summary>
        /// <param name="id">The Work Order ID.</param>
        /// <returns>No Content.</returns>
        [HttpPost("{id}/allocate-materials")]
        [ProducesResponseType(204)]
        [HasPermission("manufacturing:workorders:update")]
        public async Task<IActionResult> AllocateMaterials(Guid id)
        {
            var command = new AllocateMaterialsToWorkOrderCommand { WorkOrderId = id };
            await _mediator.Send(command);
            return NoContent();
        }

        /// <summary>
        /// Records the actual consumption of raw materials during production.
        /// </summary>
        /// <param name="id">The Work Order ID.</param>
        /// <param name="command">The consumption details.</param>
        /// <returns>No Content.</returns>
        [HttpPost("{id}/consume-materials")]
        [ProducesResponseType(204)]
        [HasPermission("manufacturing:workorders:update")]
        public async Task<IActionResult> ConsumeMaterials(Guid id, [FromBody] ConsumeMaterialsCommand command)
        {
            if (id != command.WorkOrderId) return BadRequest("Mismatched WorkOrderId.");
            await _mediator.Send(command);
            return NoContent();
        }

        /// <summary>
        /// Records the completion of finished goods production.
        /// </summary>
        /// <param name="id">The Work Order ID.</param>
        /// <param name="command">The production details (quantity produced).</param>
        /// <returns>No Content.</returns>
        [HttpPost("{id}/produce-goods")]
        [ProducesResponseType(204)]
        [HasPermission("manufacturing:workorders:update")]
        public async Task<IActionResult> ProduceGoods(Guid id, [FromBody] ProduceFinishedGoodsCommand command)
        {
            if (id != command.WorkOrderId) return BadRequest("Mismatched WorkOrderId.");
            await _mediator.Send(command);
            return NoContent();
        }
    }
}
