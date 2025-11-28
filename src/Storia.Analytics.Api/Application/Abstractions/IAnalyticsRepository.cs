using StorIA.Analytics.Api.Features.HRM.Queries;
using StorIA.Analytics.Api.Models.HRM;
using StorIA.Storia.Analytics.Api.Features.Losses;
using StorIA.Storia.Analytics.Api.Features.Procurement.Queries;
using StorIA.Storia.Analytics.Api.Models;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace StorIA.Analytics.Api.Application.Abstractions
{
    /// <summary>
    /// Defines the contract for data access to the analytics storage engine (e.g., ClickHouse).
    /// </summary>
    /// <remarks>
    /// This interface abstracts the underlying analytical database queries. Implementations should handle
    /// efficient data retrieval, aggregation, and mapping to DTOs.
    /// </remarks>
    public interface IAnalyticsRepository
    {
        /// <summary>
        /// Retrieves headcount data based on the provided query criteria.
        /// </summary>
        /// <param name="query">
        /// The query object containing filters for department, location, and date range.
        /// Cannot be null.
        /// </param>
        /// <param name="cancellationToken">
        /// A token to monitor for cancellation requests.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains a collection of <see cref="HeadcountDto"/>.
        /// </returns>
        Task<IEnumerable<HeadcountDto>> GetHeadcountAsync(GetHeadcountQuery query, CancellationToken cancellationToken);

        /// <summary>
        /// Retrieves labor cost analysis data based on the provided query criteria.
        /// </summary>
        /// <param name="query">
        /// The query object containing filters for cost centers and periods.
        /// Cannot be null.
        /// </param>
        /// <param name="cancellationToken">
        /// A token to monitor for cancellation requests.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains a collection of <see cref="LaborCostDto"/>.
        /// </returns>
        Task<IEnumerable<LaborCostDto>> GetLaborCostAsync(GetLaborCostQuery query, CancellationToken cancellationToken);

        /// <summary>
        /// Retrieves a summary of losses based on the provided query criteria.
        /// </summary>
        /// <param name="query">
        /// The query object containing filters for loss types and timeframes.
        /// Cannot be null.
        /// </param>
        /// <param name="cancellationToken">
        /// A token to monitor for cancellation requests.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains a collection of <see cref="LossSummaryDto"/>.
        /// </returns>
        Task<IEnumerable<LossSummaryDto>> GetLossSummaryAsync(GetLossSummaryQuery query, CancellationToken cancellationToken);

        /// <summary>
        /// Retrieves the accounts payable aging report.
        /// </summary>
        /// <param name="query">
        /// The query object specifying the 'as-of' date and aging buckets.
        /// Cannot be null.
        /// </param>
        /// <param name="cancellationToken">
        /// A token to monitor for cancellation requests.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains a <see cref="PayablesAgingDto"/> with aging buckets.
        /// </returns>
        Task<PayablesAgingDto> GetPayablesAgingAsync(GetPayablesAgingQuery query, CancellationToken cancellationToken);

        /// <summary>
        /// Retrieves procurement spend analysis data.
        /// </summary>
        /// <param name="query">
        /// The query object containing filters for categories, suppliers, and time periods.
        /// Cannot be null.
        /// </param>
        /// <param name="cancellationToken">
        /// A token to monitor for cancellation requests.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains a <see cref="SpendAnalysisDto"/> with spend breakdown.
        /// </returns>
        Task<SpendAnalysisDto> GetSpendAnalysisAsync(GetSpendAnalysisQuery query, CancellationToken cancellationToken);
    }
}
