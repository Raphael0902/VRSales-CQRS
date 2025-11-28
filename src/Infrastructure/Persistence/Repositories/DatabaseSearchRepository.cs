using System;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;

using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.ReadModels;
using StorIA.Infrastructure.Persistence.EntityFrameworkCore;
using StorIA.Infrastructure.Projections;

namespace StorIA.Infrastructure.Persistence.Repositories
{
    /// <summary>
    /// A fallback implementation of <see cref="ISearchRepository{T}"/> that performs search queries
    /// directly against the SQL database (using EF Core).
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Use Case:</b>
    /// Used when the full-text search engine (Elasticsearch) is disabled or unavailable.
    /// This allows the application to function in a "degraded" mode with basic search capabilities (SQL LIKE queries).
    /// </para>
    /// <para>
    /// <b>Limitations:</b>
    /// Performance is significantly worse than a dedicated search engine for large datasets or complex queries.
    /// </para>
    /// </remarks>
    /// <typeparam name="T">The document type.</typeparam>
    public class DatabaseSearchRepository<T> : ISearchRepository<T> where T : class
    {
        private readonly AppDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="DatabaseSearchRepository{T}"/>.
        /// </summary>
        public DatabaseSearchRepository(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Performs a basic search using SQL predicates.
        /// </summary>
        /// <param name="query">The search term.</param>
        /// <param name="page">Page number (1-based).</param>
        /// <param name="pageSize">Items per page.</param>
        /// <returns>A paged result set.</returns>
        public async Task<PagedResult<T>> SearchAsync(string query, int page, int pageSize)
        {
            // Specialized logic for Customer Search
            if (typeof(T) == typeof(CustomerDocument))
            {
                var dbSet = _context.Set<CustomerReadModel>();
                var queryable = dbSet.AsQueryable();

                if (!string.IsNullOrEmpty(query))
                {
                    // Naive LIKE query. Performance penalty: Table scan likely.
                    queryable = queryable.Where(c => c.Name.Contains(query) || c.TaxId.Contains(query));
                }

                var totalCount = await queryable.CountAsync();
                var items = await queryable.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

                var customerDocuments = items.Select(c => new CustomerDocument
                {
                    Id = c.Id,
                    Name = c.Name,
                    TaxId = c.TaxId,
                    CreatedAt = DateTime.UtcNow // Metadata not stored in read model, defaulting.
                }).Cast<T>();

                return new PagedResult<T>(customerDocuments, totalCount, page, pageSize);
            }

            // Default: Return empty for unsupported types to avoid runtime crashes.
            return new PagedResult<T>(Enumerable.Empty<T>(), 0, page, pageSize);
        }

        /// <summary>
        /// No-op. The Read Model is maintained by the Projection engine, not by direct indexing calls from this repository.
        /// </summary>
        public Task IndexAsync(T document)
        {
            return Task.CompletedTask;
        }

        /// <summary>
        /// Deletes a document from the read model.
        /// </summary>
        public async Task DeleteAsync(string id)
        {
            if (typeof(T) == typeof(CustomerDocument) && Guid.TryParse(id, out var guid))
            {
                var customer = await _context.Set<CustomerReadModel>().FindAsync(guid);
                if (customer != null)
                {
                    _context.Set<CustomerReadModel>().Remove(customer);
                    await _context.SaveChangesAsync();
                }
            }
        }
    }
}
