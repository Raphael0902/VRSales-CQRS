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
using System.Threading;
using System.Threading.Tasks;

using ClickHouse.Client.ADO;

using MediatR;

using Microsoft.Extensions.Logging;

using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Queries;

namespace StorIA.Infrastructure.Handlers
{
    /// <summary>
    /// Handles the retrieval of aggregated sales analytics for a specific date range.
    /// Queries the ClickHouse OLAP database for high-performance analytical processing.
    /// </summary>
    public class GetSalesAnalyticsQueryHandler : IRequestHandler<GetSalesAnalyticsQuery, SalesAnalyticsDto>
    {
        private readonly ClickHouseConnection _connection;
        private readonly ILogger<GetSalesAnalyticsQueryHandler> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="GetSalesAnalyticsQueryHandler"/>.
        /// </summary>
        /// <param name="connection">The ADO.NET connection to ClickHouse.</param>
        /// <param name="logger">Logger.</param>
        public GetSalesAnalyticsQueryHandler(ClickHouseConnection connection, ILogger<GetSalesAnalyticsQueryHandler> logger)
        {
            _connection = connection;
            _logger = logger;
        }

        /// <summary>
        /// Executes the analytical query.
        /// </summary>
        /// <param name="request">Query parameters (Start/End Date).</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Aggregated sales metrics.</returns>
        /// <performance>
        /// Offloads aggregation (SUM, AVG, COUNT) to ClickHouse column-store.
        /// Extremely fast for large datasets compared to row-based SQL aggregations.
        /// </performance>
        public async Task<SalesAnalyticsDto> Handle(GetSalesAnalyticsQuery request, CancellationToken cancellationToken)
        {
            _logger.LogInformation(
                "Handling GetSalesAnalyticsQuery for period: {StartDate} to {EndDate}",
                request.StartDate,
                request.EndDate
            );

            await _connection.OpenAsync(cancellationToken);
            await using var command = _connection.CreateCommand();

            command.CommandText = @"
                SELECT
                    sum(TotalAmount) AS TotalRevenue,
                    count() AS TotalOrders,
                    avg(TotalAmount) AS AverageOrderValue
                FROM sales_analytics
                WHERE BilledAt BETWEEN @startDate AND @endDate";

            command.Parameters.Add(new ClickHouse.Client.ADO.Parameters.ClickHouseDbParameter
            {
                ParameterName = "startDate",
                Value = request.StartDate
            });
            command.Parameters.Add(new ClickHouse.Client.ADO.Parameters.ClickHouseDbParameter
            {
                ParameterName = "endDate",
                Value = request.EndDate
            });

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            if (await reader.ReadAsync(cancellationToken))
            {
                return new SalesAnalyticsDto
                {
                    TotalRevenue = reader.GetDecimal(0),
                    TotalOrders = reader.GetInt64(1),
                    AverageOrderValue = reader.GetDecimal(2)
                };
            }

            return new SalesAnalyticsDto(); // Return empty DTO if no data
        }
    }
}
