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
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Financials.Commands;
using StorIA.Core.Application.Financials.Queries;
using StorIA.Infrastructure.Security;

namespace StorIA.API.Controllers
{
    /// <summary>
    /// Controller for managing Accounts Payable/Receivable invoices.
    /// </summary>
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/invoices")]
    [Authorize]
    public class InvoicesController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly Core.Application.Interfaces.IUserResolverService _userResolver;

        /// <summary>
        /// Initializes a new instance of the <see cref="InvoicesController"/> class.
        /// </summary>
        /// <param name="mediator">The MediatR instance.</param>
        /// <param name="userResolver">Service to resolve current user identity.</param>
        public InvoicesController(IMediator mediator, Core.Application.Interfaces.IUserResolverService userResolver)
        {
            _mediator = mediator;
            _userResolver = userResolver;
        }

        /// <summary>
        /// Retrieves a paginated list of invoices.
        /// </summary>
        /// <param name="pageNumber">Page number.</param>
        /// <param name="pageSize">Items per page.</param>
        /// <returns>A paginated list of invoices.</returns>
        [HttpGet]
        [HasPermission("financials.invoice.read")]
        [ProducesResponseType(typeof(PagedResult<InvoiceDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetInvoices([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            var query = new GetInvoicesQuery(pageNumber, pageSize);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        /// <summary>
        /// DTO for payment registration.
        /// </summary>
        public record RegisterPaymentRequest([Required] decimal AmountPaid);

        /// <summary>
        /// Registers a payment transaction against a specific invoice.
        /// </summary>
        /// <param name="id">The invoice ID.</param>
        /// <param name="request">The payment amount.</param>
        /// <returns>No Content if successful.</returns>
        [HttpPost("{id:guid}/register-payment")]
        [HasPermission("financials.invoice.pay")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RegisterPayment(Guid id, [FromBody] RegisterPaymentRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // AUDIT:
            // Ensure we capture who made the payment.
            var userId = _userResolver.GetUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(new { message = "User ID could not be resolved." });
            }

            var command = new RegisterPaymentCommand(id, request.AmountPaid, userId);

            try
            {
                await _mediator.Send(command);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                // BUSINESS RULE VIOLATION:
                // e.g. Payment exceeds balance, or invoice is cancelled.
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
