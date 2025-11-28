using System.Threading.Tasks;

using StorIA.Core.Application.DTOs;

namespace StorIA.Core.Application.Interfaces
{
    /// <summary>
    /// Defines a generic repository for full-text search operations.
    /// This abstraction allows the search provider (e.g., Elasticsearch, database) to be swapped out.
    /// </summary>
    /// <typeparam name="T">The type of the document to be searched.</typeparam>
    public interface ISearchRepository<T> where T : class
    {
        /// <summary>
        /// Performs a paginated search for documents matching a given query.
        /// </summary>
        /// <param name="query">The search query string.</param>
        /// <param name="page">The page number to retrieve.</param>
        /// <param name="pageSize">The number of items per page.</param>
        /// <returns>A PagedResult containing the search results.</returns>
        Task<PagedResult<T>> SearchAsync(string query, int page, int pageSize);

        /// <summary>
        /// Adds or updates a document in the search index.
        /// </summary>
        /// <param name="document">The document to index.</param>
        Task IndexAsync(T document);

        /// <summary>
        /// Deletes a document from the search index by its ID.
        /// </summary>
        /// <param name="id">The unique identifier of the document to delete.</param>
        Task DeleteAsync(string id);
    }
}
