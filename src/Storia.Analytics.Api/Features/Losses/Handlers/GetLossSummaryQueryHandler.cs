using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using StorIA.Analytics.Api.Application.Abstractions;
using StorIA.Storia.Analytics.Api.Features.Losses;
using StorIA.Storia.Analytics.Api.Models;

namespace StorIA.Storia.Analytics.Api.Features.Losses
{
    /// <summary>
    /// Handles the execution of the <see cref="GetLossSummaryQuery"/>.
    /// </summary>
    /// <remarks>
    /// Retrieves loss summary data from the analytics repository based on the provided date range.
    /// </remarks>
    public class GetLossSummaryQueryHandler : IRequestHandler<GetLossSummaryQuery, IEnumerable<LossSummaryDto>>
    {
        private readonly IAnalyticsRepository _analyticsRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="GetLossSummaryQueryHandler"/> class.
        /// </summary>
        /// <param name="analyticsRepository">The repository provider for analytics data.</param>
        public GetLossSummaryQueryHandler(IAnalyticsRepository analyticsRepository)
        {
            _analyticsRepository = analyticsRepository;
        }

        /// <summary>
        /// Processes the loss summary query asynchronously.
        /// </summary>
        /// <param name="request">The query parameters defining the date range.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>
        /// A task representing the asynchronous operation, containing the list of loss summaries.
        /// </returns>
        public async Task<IEnumerable<LossSummaryDto>> Handle(GetLossSummaryQuery request, CancellationToken cancellationToken)
        {
            // Delegate execution to the repository layer
            return await _analyticsRepository.GetLossSummaryAsync(request, cancellationToken);
        }
    }
}
