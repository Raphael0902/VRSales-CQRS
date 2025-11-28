using MediatR;

using StorIA.Core.Application.DTOs;

namespace StorIA.Core.Application.Queries
{
    /// <summary>
    /// Query to search for customers using a full-text search term.
    /// This query is now handled by a handler that uses the ISearchRepository abstraction.
    /// </summary>
    /// <param name="SearchTerm">The term to search for in customer names, tax IDs, etc.</param>
    /// <param name="Page">The page number to retrieve.</param>
    /// <param name="PageSize">The number of items per page.</param>
    public record SearchCustomersQuery(string SearchTerm, int Page = 1, int PageSize = 10) : IRequest<PagedResult<CustomerDto>>;
}
