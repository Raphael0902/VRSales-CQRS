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

using StorIA.Core.Application.Queries;

namespace StorIA.Api.Controllers
{
    /// <summary>
    /// Controller for generating system reports and analytics.
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/v{version:apiVersion}/reports")]
    public class ReportsController : ControllerBase
    {
        private readonly IMediator _mediator;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReportsController"/> class.
        /// </summary>
        /// <param name="mediator">The MediatR instance.</param>
        public ReportsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Generates a sales analytics report for a specified date range.
        /// </summary>
        /// <remarks>
        /// <para>
        /// The report includes total revenue, order count, and top-selling items.
        /// The date range is limited to 365 days to prevent performance degradation.
        /// </para>
        /// </remarks>
        /// <param name="startDate">The start date (inclusive) in UTC.</param>
        /// <param name="endDate">The end date (inclusive) in UTC.</param>
        /// <returns>The analytics data.</returns>
        /// <response code="400">If dates are invalid or range exceeds limit.</response>
        [HttpGet("sales-analytics")]
        public async Task<IActionResult> GetSalesAnalytics([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            if (startDate.Kind != DateTimeKind.Utc || endDate.Kind != DateTimeKind.Utc)
            {
                return BadRequest("Start and end dates must be in UTC.");
            }
            if (startDate >= endDate)
            {
                return BadRequest("Start date must be before end date.");
            }
            if ((endDate - startDate).TotalDays > 365)
            {
                return BadRequest("The date range cannot exceed 365 days.");
            }

            var query = new GetSalesAnalyticsQuery(startDate, endDate);
            var result = await _mediator.Send(query);
            return Ok(result);
        }
    }
}
