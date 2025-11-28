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
using StorIA.Core.Application.Sales.Commands;
using StorIA.Core.Domain.Entities;
using StorIA.Infrastructure.Security;

namespace StorIA.API.Controllers
{
    /// <summary>
    /// Controller for managing the full lifecycle of Sales Orders.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Supports creating orders from quotes, processing shipments (logic pending), and billing orders.
    /// </para>
    /// </remarks>
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/sales/orders")]
    [Authorize]
    public class SalesController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly Core.Application.Interfaces.IUserResolverService _userResolver;

        /// <summary>
        /// Initializes a new instance of the <see cref="SalesController"/> class.
        /// </summary>
        /// <param name="mediator">The MediatR instance.</param>
        /// <param name="userResolver">Service to resolve the current user.</param>
        public SalesController(IMediator mediator, Core.Application.Interfaces.IUserResolverService userResolver)
        {
            _mediator = mediator;
            _userResolver = userResolver;
        }

        /// <summary>
        /// DTO for creating a sales order from a quote.
        /// </summary>
        /// <param name="TenantId">The tenant ID.</param>
        /// <param name="ShippingAddress">The shipping address.</param>
        /// <param name="BillingAddress">The billing address.</param>
        public record CreateSalesOrderFromQuoteRequest(
            Guid TenantId,
            Address ShippingAddress,
            Address BillingAddress
        );

        /// <summary>
        /// Converts an accepted Sales Quote into a confirmed Sales Order.
        /// </summary>
        /// <param name="quoteId">The ID of the quote to convert.</param>
        /// <param name="request">Additional order details (addresses).</param>
        /// <returns>The ID of the created Sales Order.</returns>
        [HttpPost("from-quote/{quoteId:guid}")]
        [HasPermission("sales.order.create")]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateFromQuote(Guid quoteId, [FromBody] CreateSalesOrderFromQuoteRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var command = new CreateSalesOrderFromQuoteCommand(
                request.TenantId,
                quoteId,
                request.ShippingAddress,
                request.BillingAddress
            );

            try
            {
                var salesOrderId = await _mediator.Send(command);
                // 201 Created.
                return CreatedAtAction(null, new { id = salesOrderId }, salesOrderId);
            }
            catch (InvalidOperationException ex)
            {
                // e.g., Quote not in 'Accepted' state.
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Bills a shipped Sales Order, generating the necessary invoice and financial records.
        /// </summary>
        /// <param name="id">The Sales Order ID.</param>
        /// <returns>No Content.</returns>
        [HttpPost("{id:guid}/bill")]
        [HasPermission("sales.order.bill")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> BillSalesOrder(Guid id)
        {
            var userId = _userResolver.GetUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(new { message = "User ID could not be resolved." });
            }

            var command = new BillSalesOrderCommand(id, userId);
            try
            {
                await _mediator.Send(command);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Retrieves a paginated list of all sales orders.
        /// </summary>
        /// <param name="pageNumber">Page number.</param>
        /// <param name="pageSize">Items per page.</param>
        /// <returns>A paginated list of orders.</returns>
        [HttpGet]
        [HasPermission("sales.order.read")]
        [ProducesResponseType(typeof(PagedResult<SalesOrderDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSalesOrders([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            var query = new Core.Application.Sales.Queries.GetSalesOrdersQuery(pageNumber, pageSize);
            var result = await _mediator.Send(query);
            return Ok(result);
        }
    }
}
