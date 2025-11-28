/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StorIA.Core.Application.Features.Manufacturing.BOMs.Commands;
using StorIA.Core.Application.Features.Manufacturing.BOMs.Queries;
using StorIA.Infrastructure.Security;

using StorIA.Core.Domain.ReadModels;

namespace StorIA.Api.Controllers.v1
{
    /// <summary>
    /// Controller for managing Bills of Materials (BOMs).
    /// </summary>
    /// <remarks>
    /// <para>
    /// A BOM defines the list of raw materials, sub-assemblies, and quantities needed to manufacture an end product.
    /// </para>
    /// </remarks>
    [ApiController]
    [Authorize]
    [Route("api/v1/manufacturing/boms")]
    public class BOMsController : ControllerBase
    {
        private readonly IMediator _mediator;

        /// <summary>
        /// Initializes a new instance of the <see cref="BOMsController"/> class.
        /// </summary>
        /// <param name="mediator">The MediatR instance.</param>
        public BOMsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Creates a new Bill of Materials for a finished good.
        /// </summary>
        /// <param name="command">The BOM definition.</param>
        /// <returns>The ID of the new BOM.</returns>
        [HttpPost]
        [ProducesResponseType(typeof(Guid), 201)]
        [HasPermission("manufacturing:boms:create")]
        public async Task<IActionResult> CreateBOM([FromBody] CreateBOMCommand command)
        {
            var bomId = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetBOMForProduct), new { finishedGoodId = command.FinishedGoodId }, new { id = bomId });
        }

        /// <summary>
        /// Retrieves the active Bill of Materials for a specific product.
        /// </summary>
        /// <param name="finishedGoodId">The ID of the product (Finished Good).</param>
        /// <returns>The BOM details.</returns>
        [HttpGet("by-product/{finishedGoodId}")]
        [ProducesResponseType(typeof(BillOfMaterialsReadModel), 200)]
        [HasPermission("manufacturing:boms:read")]
        public async Task<IActionResult> GetBOMForProduct(Guid finishedGoodId)
        {
            var query = new GetBOMForProductQuery { FinishedGoodId = finishedGoodId };
            var result = await _mediator.Send(query);
            if (result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }
    }
}
