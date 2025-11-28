using MediatR;
using StorIA.Analytics.Api.Models.HRM;
using System;
using System.Collections.Generic;

namespace StorIA.Analytics.Api.Features.HRM.Queries
{
    /// <summary>
    /// Represents a request to retrieve headcount statistics.
    /// </summary>
    /// <remarks>
    /// This query supports filtering by date, department, and location.
    /// If specific filters are omitted, the query returns aggregated data.
    /// </remarks>
    public class GetHeadcountQuery : IRequest<IEnumerable<HeadcountDto>>
    {
        /// <summary>
        /// Gets or sets the cutoff date for the headcount snapshot.
        /// </summary>
        /// <value>
        /// The date/time for which to retrieve the headcount.
        /// If null, the latest available data is returned.
        /// </value>
        public DateTime? AsOfDate { get; set; }

        /// <summary>
        /// Gets or sets the target department filter.
        /// </summary>
        /// <value>
        /// The name or identifier of the department.
        /// If null, data includes all departments.
        /// </value>
        public string? Department { get; set; }

        /// <summary>
        /// Gets or sets the target location filter.
        /// </summary>
        /// <value>
        /// The name or identifier of the location.
        /// If null, data includes all locations.
        /// </value>
        public string? Location { get; set; }
    }
}
