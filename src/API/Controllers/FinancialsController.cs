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
using StorIA.Core.Application.Financials.Commands;
using StorIA.Core.Application.Financials.Queries;
using StorIA.Infrastructure.Security;

namespace StorIA.API.Controllers
{
    /// <summary>
    /// Controller for managing core financial operations (GL, Chart of Accounts).
    /// </summary>
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize]
    public class FinancialsController : ControllerBase
    {
        private readonly IMediator _mediator;

        /// <summary>
        /// Initializes a new instance of the <see cref="FinancialsController"/> class.
        /// </summary>
        /// <param name="mediator">The MediatR instance.</param>
        public FinancialsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Creates a new financial account in the Chart of Accounts.
        /// </summary>
        /// <param name="command">The account creation command.</param>
        /// <returns>The ID of the created account.</returns>
        [HttpPost("accounts")]
        [HasPermission("financials.account.create")]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateAccount([FromBody] CreateAccountCommand command)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var accountId = await _mediator.Send(command);
            return CreatedAtAction(null, new { id = accountId }, accountId);
        }

        /// <summary>
        /// Records a new double-entry journal transaction.
        /// </summary>
        /// <remarks>
        /// <para>
        /// This endpoint ensures the transaction is balanced (Total Debits = Total Credits) before accepting it.
        /// </para>
        /// </remarks>
        /// <param name="command">The journal entry details.</param>
        /// <returns>Accepted (202) if the transaction is queued or processed.</returns>
        [HttpPost("journal-entries")]
        [HasPermission("financials.journal.create")]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateJournalEntry([FromBody] CreateJournalEntryCommand command)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                await _mediator.Send(command);
                return Accepted();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Retrieves a paginated list of financial accounts.
        /// </summary>
        [HttpGet("accounts")]
        [HasPermission("financials.account.read")]
        [ProducesResponseType(typeof(PagedResult<AccountDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAccounts([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            var query = new GetAccountsQuery(pageNumber, pageSize);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves the General Ledger (GL) report.
        /// </summary>
        /// <param name="pageNumber">Page number.</param>
        /// <param name="pageSize">Page size.</param>
        /// <param name="startDate">Filter start date.</param>
        /// <param name="endDate">Filter end date.</param>
        /// <param name="accountId">Filter by specific account ID.</param>
        /// <returns>A paginated list of GL entries.</returns>
        [HttpGet("general-ledger")]
        [HasPermission("financials.report.read")]
        [ProducesResponseType(typeof(PagedResult<GeneralLedgerEntryDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetGeneralLedger([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 50, [FromQuery] DateTime? startDate = null, [FromQuery] DateTime? endDate = null, [FromQuery] Guid? accountId = null)
        {
            var query = new GetGeneralLedgerQuery(pageNumber, pageSize, startDate, endDate, accountId);
            var result = await _mediator.Send(query);
            return Ok(result);
        }
    }
}
