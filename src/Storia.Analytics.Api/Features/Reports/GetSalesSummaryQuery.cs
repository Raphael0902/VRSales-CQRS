using System;
using MediatR;

namespace Storia.Analytics.Api.Features.Reports;

/// <summary>
/// Represents a query to retrieve a high-level summary of sales data.
/// </summary>
/// <remarks>
/// This query is cacheable to reduce load on the OLAP database for frequent access.
/// </remarks>
public record GetSalesSummaryQuery : ICacheableQuery<GetSalesSummaryQuery.Result>
{
    /// <summary>
    /// Gets the cache key for this query.
    /// </summary>
    /// <value>
    /// Returns "SalesSummary".
    /// </value>
    public string CacheKey => "SalesSummary";

    /// <summary>
    /// Gets the cache duration for this query.
    /// </summary>
    /// <value>
    /// Returns 5 minutes.
    /// </value>
    public TimeSpan? CacheDuration => TimeSpan.FromMinutes(5);

    /// <summary>
    /// Encapsulates the metrics returned by the sales summary query.
    /// </summary>
    public record Result
    {
        /// <summary>
        /// Gets the total number of sales transactions.
        /// </summary>
        /// <value>A long integer count.</value>
        public long TotalSalesCount { get; init; }

        /// <summary>
        /// Gets the total revenue generated.
        /// </summary>
        /// <value>A decimal monetary value.</value>
        public decimal TotalRevenue { get; init; }

        /// <summary>
        /// Gets the average value of a sales order.
        /// </summary>
        /// <value>A decimal monetary value.</value>
        public decimal AverageOrderValue { get; init; }

        /// <summary>
        /// Gets the timestamp when this summary was generated.
        /// </summary>
        /// <value>The UTC date and time.</value>
        public DateTime GeneratedAtUtc { get; init; }
    }
}
