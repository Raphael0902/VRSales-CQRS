using MediatR;
using System;
using System.Collections.Generic;
using StorIA.Storia.Analytics.Api.Models;

namespace StorIA.Storia.Analytics.Api.Features.Losses;

/// <summary>
/// Represents a query to retrieve a summary of losses within a specified date range.
/// </summary>
/// <param name="StartDate">The start date of the reporting period (inclusive).</param>
/// <param name="EndDate">The end date of the reporting period (inclusive).</param>
/// <returns>A collection of <see cref="LossSummaryDto"/> representing the loss data.</returns>
public record GetLossSummaryQuery(DateTime StartDate, DateTime EndDate) : IRequest<IEnumerable<LossSummaryDto>>;
