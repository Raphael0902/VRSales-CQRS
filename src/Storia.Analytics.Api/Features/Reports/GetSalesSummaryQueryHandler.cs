using System;
using System.Threading;
using System.Threading.Tasks;
using ClickHouse.Client.ADO;
using Dapper;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Storia.Analytics.Api.Features.Reports;

/// <summary>
/// Handles the execution of the <see cref="GetSalesSummaryQuery"/>.
/// </summary>
/// <remarks>
/// Executes a direct aggregation query against the ClickHouse database to compute sales metrics.
/// </remarks>
public class GetSalesSummaryQueryHandler : IRequestHandler<GetSalesSummaryQuery, GetSalesSummaryQuery.Result>
{
    private readonly ClickHouseConnection _clickHouseConnection;
    private readonly ILogger<GetSalesSummaryQueryHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetSalesSummaryQueryHandler"/> class.
    /// </summary>
    /// <param name="clickHouseConnection">The connection to the ClickHouse database.</param>
    /// <param name="logger">The logger instance.</param>
    public GetSalesSummaryQueryHandler(ClickHouseConnection clickHouseConnection, ILogger<GetSalesSummaryQueryHandler> logger)
    {
        _clickHouseConnection = clickHouseConnection;
        _logger = logger;
    }

    /// <summary>
    /// Executes the sales summary query.
    /// </summary>
    /// <param name="request">The query request.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>
    /// A task containing the <see cref="GetSalesSummaryQuery.Result"/> with aggregated metrics.
    /// </returns>
    /// <exception cref="Exception">Propagates any exception related to database connectivity or query execution.</exception>
    public async Task<GetSalesSummaryQuery.Result> Handle(GetSalesSummaryQuery request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Handling GetSalesSummaryQuery: executing query against ClickHouse.");

        try
        {
            // Ensure the connection is open before querying
            await _clickHouseConnection.OpenAsync(cancellationToken);

            // CLICKHOUSE FAST PATH:
            // This query uses ClickHouse's optimized columnar processing.
            // Aggregates (count, sum, avg) are computed directly on the storage shards where possible.
            const string sql = @"
                SELECT
                    count() AS TotalSalesCount,
                    sum(TotalAmount) AS TotalRevenue,
                    avg(TotalAmount) AS AverageOrderValue
                FROM fact_sales";

            var summary = await _clickHouseConnection.QuerySingleOrDefaultAsync<dynamic>(sql);

            if (summary == null)
            {
                // Handle case where table is empty
                return new GetSalesSummaryQuery.Result();
            }

            // Map dynamic result to typed DTO
            return new GetSalesSummaryQuery.Result
            {
                TotalSalesCount = (long)(summary.TotalSalesCount ?? 0),
                TotalRevenue = (decimal)(summary.TotalRevenue ?? 0m),
                AverageOrderValue = (decimal)(summary.AverageOrderValue ?? 0m),
                GeneratedAtUtc = DateTime.UtcNow
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while executing the sales summary query in ClickHouse.");
            // Re-throw to allow the global exception handler (if any) or pipeline behavior to react
            throw;
        }
    }
}
