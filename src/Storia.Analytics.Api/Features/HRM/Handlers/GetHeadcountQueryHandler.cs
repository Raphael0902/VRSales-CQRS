using MediatR;
using StorIA.Analytics.Api.Application.Abstractions;
using StorIA.Analytics.Api.Features.HRM.Queries;
using StorIA.Analytics.Api.Models.HRM;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace StorIA.Analytics.Api.Features.HRM.Handlers
{
    /// <summary>
    /// Handles the execution of the <see cref="GetHeadcountQuery"/>.
    /// </summary>
    /// <remarks>
    /// Orchestrates the data retrieval from the analytics repository.
    /// </remarks>
    public class GetHeadcountQueryHandler : IRequestHandler<GetHeadcountQuery, IEnumerable<HeadcountDto>>
    {
        private readonly IAnalyticsRepository _analyticsRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="GetHeadcountQueryHandler"/> class.
        /// </summary>
        /// <param name="analyticsRepository">The repository to access analytics data.</param>
        public GetHeadcountQueryHandler(IAnalyticsRepository analyticsRepository)
        {
            _analyticsRepository = analyticsRepository;
        }

        /// <summary>
        /// Processes the headcount query.
        /// </summary>
        /// <param name="request">The query parameters.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>
        /// A task representing the asynchronous operation, containing the list of headcount records.
        /// </returns>
        public async Task<IEnumerable<HeadcountDto>> Handle(GetHeadcountQuery request, CancellationToken cancellationToken)
        {
            // Delegate directly to the repository implementation
            return await _analyticsRepository.GetHeadcountAsync(request, cancellationToken);
        }
    }
}
