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
using System.Threading;
using System.Threading.Tasks;

using MediatR;

using Microsoft.Extensions.Logging;

using StackExchange.Redis;

using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Queries;

namespace StorIA.Infrastructure.Handlers
{
    /// <summary>
    /// Handles the retrieval of real-time dashboard metrics.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Performance Optimization:</b>
    /// Queries pre-computed counters in Redis instead of scanning the database.
    /// This ensures O(1) performance even with millions of daily records.
    /// </para>
    /// </remarks>
    public class GetDashboardMetricsQueryHandler : IRequestHandler<GetDashboardMetricsQuery, DashboardMetricsDto>
    {
        private readonly IConnectionMultiplexer _redis;
        private readonly ILogger<GetDashboardMetricsQueryHandler> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDashboardMetricsQueryHandler"/>.
        /// </summary>
        /// <param name="redis">The Redis connection for accessing counters.</param>
        /// <param name="logger">Diagnostic logger.</param>
        public GetDashboardMetricsQueryHandler(IConnectionMultiplexer redis, ILogger<GetDashboardMetricsQueryHandler> logger)
        {
            _redis = redis;
            _logger = logger;
        }

        /// <summary>
        /// Fetches current day metrics.
        /// </summary>
        /// <param name="request">The query object.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>A DTO containing sales and order counts.</returns>
        public async Task<DashboardMetricsDto> Handle(GetDashboardMetricsQuery request, CancellationToken cancellationToken)
        {
            var db = _redis.GetDatabase();
            var today = DateTime.UtcNow.ToString("yyyy-MM-dd");

            // Keys are updated by domain event handlers (e.g., OrderCreated).
            var dailySalesKey = $"dashboard:sales_total:{today}";
            var uniqueOrdersKey = $"dashboard:unique_orders:{today}";

            _logger.LogInformation("Fetching dashboard metrics from Redis for keys: {SalesKey}, {OrdersKey}", dailySalesKey, uniqueOrdersKey);

            // Pipelining could be used here if more keys were added.
            var salesValue = await db.StringGetAsync(dailySalesKey);

            // Uses HyperLogLog or Set cardinality for unique counts.
            var uniqueOrdersCount = await db.SetLengthAsync(uniqueOrdersKey);

            return new DashboardMetricsDto
            {
                TotalSalesToday = salesValue.HasValue ? (decimal)salesValue : 0,
                UniqueOrdersToday = uniqueOrdersCount
            };
        }
    }
}
