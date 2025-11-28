using ClickHouse.Client.ADO;
using Dapper;
using Microsoft.Extensions.Logging;
using StorIA.Analytics.Api.Application.Abstractions;
using StorIA.Analytics.Api.Features.HRM.Queries;
using StorIA.Analytics.Api.Models.HRM;
using StorIA.Storia.Analytics.Api.Features.Losses;
using StorIA.Storia.Analytics.Api.Features.Procurement.Queries;
using StorIA.Storia.Analytics.Api.Models;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace StorIA.Analytics.Api.Infrastructure.Persistence
{
    /// <summary>
    /// Implements the <see cref="IAnalyticsRepository"/> using ClickHouse as the storage engine.
    /// </summary>
    /// <remarks>
    /// This repository uses Dapper for object mapping and executes parameterized SQL queries optimized for ClickHouse's columnar store.
    /// </remarks>
    public class ClickHouseAnalyticsRepository : IAnalyticsRepository
    {
        private readonly ClickHouseConnection _connection;
        private readonly ILogger<ClickHouseAnalyticsRepository> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="ClickHouseAnalyticsRepository"/> class.
        /// </summary>
        /// <param name="connection">The ClickHouse ADO.NET connection.</param>
        /// <param name="logger">The logger instance.</param>
        public ClickHouseAnalyticsRepository(ClickHouseConnection connection, ILogger<ClickHouseAnalyticsRepository> logger)
        {
            _connection = connection;
            _logger = logger;
        }

        /// <inheritdoc />
        public async Task<IEnumerable<HeadcountDto>> GetHeadcountAsync(GetHeadcountQuery query, CancellationToken cancellationToken)
        {
            var sqlBuilder = new StringBuilder("SELECT department, location, count() as count, toDate(asOfDate) as asOfDate FROM fact_headcount WHERE 1=1");
            var parameters = new DynamicParameters();

            if (query.AsOfDate.HasValue)
            {
                sqlBuilder.Append(" AND asOfDate <= @AsOfDate");
                parameters.Add("AsOfDate", query.AsOfDate.Value);
            }
            if (!string.IsNullOrEmpty(query.Department))
            {
                sqlBuilder.Append(" AND department = @Department");
                parameters.Add("Department", query.Department);
            }
            if (!string.IsNullOrEmpty(query.Location))
            {
                sqlBuilder.Append(" AND location = @Location");
                parameters.Add("Location", query.Location);
            }

            sqlBuilder.Append(" GROUP BY department, location, asOfDate ORDER BY asOfDate DESC, department, location");

            _logger.LogInformation("Executing ClickHouse Query:\nSQL: {Sql}\nParameters: {Parameters}", sqlBuilder.ToString(), parameters);

            return await _connection.QueryAsync<HeadcountDto>(sqlBuilder.ToString(), parameters);
        }

        /// <inheritdoc />
        public async Task<IEnumerable<LaborCostDto>> GetLaborCostAsync(GetLaborCostQuery query, CancellationToken cancellationToken)
        {
            var sqlBuilder = new StringBuilder("SELECT costCenter, period, sum(grossPay) as totalGrossPay, sum(netPay) as totalNetPay, sum(taxes) as totalTaxes, sum(benefits) as totalBenefits FROM fact_labor_cost WHERE 1=1");
            var parameters = new DynamicParameters();

            if (!string.IsNullOrEmpty(query.Period))
            {
                sqlBuilder.Append(" AND period = @Period");
                parameters.Add("Period", query.Period);
            }
            if (!string.IsNullOrEmpty(query.CostCenter))
            {
                sqlBuilder.Append(" AND costCenter = @CostCenter");
                parameters.Add("CostCenter", query.CostCenter);
            }

            sqlBuilder.Append(" GROUP BY costCenter, period ORDER BY period, costCenter");

            _logger.LogInformation("Executing ClickHouse Query:\nSQL: {Sql}\nParameters: {Parameters}", sqlBuilder.ToString(), parameters);

            return await _connection.QueryAsync<LaborCostDto>(sqlBuilder.ToString(), parameters);
        }

        /// <inheritdoc />
        public async Task<IEnumerable<LossSummaryDto>> GetLossSummaryAsync(GetLossSummaryQuery query, CancellationToken cancellationToken)
        {
            var sqlBuilder = new StringBuilder("SELECT toDate(DateOfLoss) AS LossDate, sum(Amount) AS TotalAmount, count() AS LossCount FROM fact_losses WHERE 1=1");
            var parameters = new DynamicParameters();

            sqlBuilder.Append(" AND DateOfLoss >= @StartDate");
            parameters.Add("StartDate", query.StartDate);

            sqlBuilder.Append(" AND DateOfLoss <= @EndDate");
            parameters.Add("EndDate", query.EndDate);

            sqlBuilder.Append(" GROUP BY LossDate ORDER BY LossDate ASC");

            _logger.LogInformation("Executing ClickHouse Query:\nSQL: {Sql}\nParameters: {Parameters}", sqlBuilder.ToString(), parameters);

            return await _connection.QueryAsync<LossSummaryDto>(sqlBuilder.ToString(), parameters);
        }

        /// <inheritdoc />
        public async Task<PayablesAgingDto> GetPayablesAgingAsync(GetPayablesAgingQuery query, CancellationToken cancellationToken)
        {
            // CLICKHOUSE SPECIFIC:
            // Uses conditional aggregation to create buckets in a single pass.
            var sql = @"
                SELECT
                    CASE
                        WHEN DueDate < today() THEN 'Overdue'
                        WHEN DueDate >= today() AND DueDate < today() + 30 THEN '0-30 Days'
                        WHEN DueDate >= today() + 30 AND DueDate < today() + 60 THEN '30-60 Days'
                        ELSE '60+ Days'
                    END AS Bucket,
                    sum(TotalAmount) AS TotalAmount
                FROM FactPayable
                GROUP BY Bucket";

            _logger.LogInformation("Executing ClickHouse Query:\nSQL: {Sql}", sql);

            var result = await _connection.QueryAsync<(string, decimal)>(sql);
            return new PayablesAgingDto
            {
                Buckets = result.Select(r => new AgingBucketDto { Name = r.Item1, TotalAmount = r.Item2 })
            };
        }

        /// <inheritdoc />
        public async Task<SpendAnalysisDto> GetSpendAnalysisAsync(GetSpendAnalysisQuery query, CancellationToken cancellationToken)
        {
            var sqlBuilder = new StringBuilder("SELECT vendor, category, sum(amount) as totalSpend FROM fact_spend WHERE 1=1");
            var parameters = new DynamicParameters();

            sqlBuilder.Append(" AND spendDate >= @StartDate");
            parameters.Add("StartDate", query.StartDate);

            sqlBuilder.Append(" AND spendDate <= @EndDate");
            parameters.Add("EndDate", query.EndDate);

            sqlBuilder.Append(" GROUP BY vendor, category ORDER BY totalSpend DESC");

            _logger.LogInformation("Executing ClickHouse Query:\nSQL: {Sql}\nParameters: {Parameters}", sqlBuilder.ToString(), parameters);

            var result = await _connection.QueryAsync<(string, decimal)>(sqlBuilder.ToString(), parameters);
            return new SpendAnalysisDto
            {
                TotalSpend = result.Sum(r => r.Item2),
                SpendByCategory = result.Select(r => new SpendByCategoryDto { Category = r.Item1, TotalAmount = r.Item2 })
            };
        }
    }
}
