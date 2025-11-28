using System.Threading;
using System.Threading.Tasks;
using MediatR;
using StorIA.Analytics.Api.Application.Abstractions;
using StorIA.Storia.Analytics.Api.Features.Procurement.Queries;
using StorIA.Storia.Analytics.Api.Models;

namespace StorIA.Storia.Analytics.Api.Features.Procurement.Handlers
{
    /// <summary>
    /// Handles the execution of the <see cref="GetSpendAnalysisQuery"/>.
    /// </summary>
    /// <remarks>
    /// Retrieves spend analysis data from the analytics repository based on the provided timeframe.
    /// </remarks>
    public class GetSpendAnalysisQueryHandler : IRequestHandler<GetSpendAnalysisQuery, SpendAnalysisDto>
    {
        private readonly IAnalyticsRepository _analyticsRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="GetSpendAnalysisQueryHandler"/> class.
        /// </summary>
        /// <param name="analyticsRepository">The repository provider for analytics data.</param>
        public GetSpendAnalysisQueryHandler(IAnalyticsRepository analyticsRepository)
        {
            _analyticsRepository = analyticsRepository;
        }

        /// <summary>
        /// Processes the spend analysis query asynchronously.
        /// </summary>
        /// <param name="request">The query parameters.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>
        /// A task representing the asynchronous operation, containing the spend analysis report.
        /// </returns>
        public async Task<SpendAnalysisDto> Handle(GetSpendAnalysisQuery request, CancellationToken cancellationToken)
        {
            // Delegate execution to the repository layer
            return await _analyticsRepository.GetSpendAnalysisAsync(request, cancellationToken);
        }
    }
}
