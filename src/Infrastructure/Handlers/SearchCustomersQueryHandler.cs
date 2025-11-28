using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using AutoMapper;

using MediatR;

using Microsoft.Extensions.Logging;

using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Application.Queries;
using StorIA.Infrastructure.Projections;

namespace StorIA.Infrastructure.Handlers
{
    /// <summary>
    /// Handles full-text search queries for customers.
    /// Delegates the actual search execution to the configured <see cref="ISearchRepository{T}"/> implementation (e.g., Elasticsearch or Database).
    /// </summary>
    public class SearchCustomersQueryHandler : IRequestHandler<SearchCustomersQuery, PagedResult<CustomerDto>>
    {
        private readonly ISearchRepository<CustomerDocument> _searchRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<SearchCustomersQueryHandler> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchCustomersQueryHandler"/>.
        /// </summary>
        public SearchCustomersQueryHandler(ISearchRepository<CustomerDocument> searchRepository, IMapper mapper, ILogger<SearchCustomersQueryHandler> logger)
        {
            _searchRepository = searchRepository;
            _mapper = mapper;
            _logger = logger;
        }

        /// <summary>
        /// Performs the search operation.
        /// </summary>
        /// <param name="request">The search criteria.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>A paged list of matching customers.</returns>
        public async Task<PagedResult<CustomerDto>> Handle(SearchCustomersQuery request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Handling SearchCustomersQuery with term: {SearchTerm}, Page: {Page}, PageSize: {PageSize}", request.SearchTerm, request.Page, request.PageSize);

            // Execute search against the index
            var pagedResult = await _searchRepository.SearchAsync(request.SearchTerm, request.Page, request.PageSize);

            // Map search documents back to DTOs
            var customerDtos = pagedResult.Items.Select(doc => new CustomerDto
            {
                Id = doc.Id,
                Name = doc.Name,
                TaxId = doc.TaxId,
            });

            return new PagedResult<CustomerDto>(customerDtos, pagedResult.TotalCount, pagedResult.PageNumber, pagedResult.PageSize);
        }
    }
}
