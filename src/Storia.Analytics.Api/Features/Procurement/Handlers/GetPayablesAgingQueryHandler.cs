using System.Threading;
using System.Threading.Tasks;
using MediatR;
using StorIA.Analytics.Api.Application.Abstractions;
using StorIA.Storia.Analytics.Api.Features.Procurement.Queries;
using StorIA.Storia.Analytics.Api.Models;

namespace StorIA.Storia.Analytics.Api.Features.Procurement.Handlers
{
    /// <summary>
    /// Handles the execution of the <see cref="GetPayablesAgingQuery"/>.
    /// </summary>
    /// <remarks>
    /// Retrieves payables aging data from the analytics repository.
    /// </remarks>
    public class GetPayablesAgingQueryHandler : IRequestHandler<GetPayablesAgingQuery, PayablesAgingDto>
    {
        private readonly IAnalyticsRepository _analyticsRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="GetPayablesAgingQueryHandler"/> class.
        /// </summary>
        /// <param name="analyticsRepository">The repository provider for analytics data.</param>
        public GetPayablesAgingQueryHandler(IAnalyticsRepository analyticsRepository)
        {
            _analyticsRepository = analyticsRepository;
        }

        /// <summary>
        /// Processes the payables aging query asynchronously.
        /// </summary>
        /// <param name="request">The query parameters.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>
        /// A task representing the asynchronous operation, containing the payables aging report.
        /// </returns>
        public async Task<PayablesAgingDto> Handle(GetPayablesAgingQuery request, CancellationToken cancellationToken)
        {
            // Delegate execution to the repository layer
            return await _analyticsRepository.GetPayablesAgingAsync(request, cancellationToken);
        }
    }
}
