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

using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Sales.Commands;
using StorIA.Core.Application.Sales.Queries;
using StorIA.Infrastructure.Security;

namespace StorIA.API.Controllers
{
    /// <summary>
    /// Controller for managing the lifecycle of Sales Quotes.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Supports creating drafts, sending to customers, and processing acceptance/rejection.
    /// </para>
    /// </remarks>
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/sales/quotes")]
    [Authorize]
    public class QuotesController : ControllerBase
    {
        private readonly IMediator _mediator;

        /// <summary>
        /// Initializes a new instance of the <see cref="QuotesController"/> class.
        /// </summary>
        /// <param name="mediator">The MediatR instance.</param>
        public QuotesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Creates a new sales quote in DRAFT status.
        /// </summary>
        /// <param name="command">The quote creation details.</param>
        /// <returns>The ID of the created quote.</returns>
        [HttpPost]
        [HasPermission("sales.quote.create")]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateQuote([FromBody] CreateQuoteCommand command)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var quoteId = await _mediator.Send(command);
            return CreatedAtAction(null, new { id = quoteId }, quoteId);
        }

        /// <summary>
        /// Retrieves a paginated list of sales quotes.
        /// </summary>
        /// <param name="pageNumber">Page number.</param>
        /// <param name="pageSize">Items per page.</param>
        /// <returns>A paginated list of quotes.</returns>
        [HttpGet]
        [HasPermission("sales.quote.read")]
        [ProducesResponseType(typeof(PagedResult<QuoteDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetQuotes([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            var query = new GetQuotesQuery(pageNumber, pageSize);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        /// <summary>
        /// Transitions a quote to the SENT status.
        /// </summary>
        /// <param name="id">The quote ID.</param>
        /// <returns>No Content.</returns>
        [HttpPut("{id:guid}/send")]
        [HasPermission("sales.quote.update")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> SendQuote(Guid id)
        {
            var command = new SendQuoteCommand(id);
            await _mediator.Send(command);
            return NoContent();
        }

        /// <summary>
        /// Marks a quote as ACCEPTED by the customer.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Typically triggers the creation of a Sales Order.
        /// </para>
        /// </remarks>
        /// <param name="id">The quote ID.</param>
        /// <returns>No Content.</returns>
        [HttpPut("{id:guid}/accept")]
        [HasPermission("sales.quote.update")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AcceptQuote(Guid id)
        {
            var command = new AcceptQuoteCommand(id);
            await _mediator.Send(command);
            return NoContent();
        }

        /// <summary>
        /// Marks a quote as REJECTED by the customer.
        /// </summary>
        /// <param name="id">The quote ID.</param>
        /// <returns>No Content.</returns>
        [HttpPut("{id:guid}/reject")]
        [HasPermission("sales.quote.update")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RejectQuote(Guid id)
        {
            var command = new RejectQuoteCommand(id);
            await _mediator.Send(command);
            return NoContent();
        }
    }
}
