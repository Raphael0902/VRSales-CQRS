using MediatR;
using StorIA.Analytics.Api.Models.HRM;
using System.Collections.Generic;

namespace StorIA.Analytics.Api.Features.HRM.Queries
{
    /// <summary>
    /// Represents a request to retrieve labor cost analysis.
    /// </summary>
    /// <remarks>
    /// Used to analyze expenses related to employee compensation across different dimensions like period and cost center.
    /// </remarks>
    public class GetLaborCostQuery : IRequest<IEnumerable<LaborCostDto>>
    {
        /// <summary>
        /// Gets or sets the fiscal or calendar period to analyze.
        /// </summary>
        /// <value>
        /// A string representing the period (e.g., "2025-Q4").
        /// If null, returns data for the current active period.
        /// </value>
        public string? Period { get; set; }

        /// <summary>
        /// Gets or sets the cost center filter.
        /// </summary>
        /// <value>
        /// The identifier for a specific cost center.
        /// If null, returns aggregated costs across all centers.
        /// </value>
        public string? CostCenter { get; set; }
    }
}
