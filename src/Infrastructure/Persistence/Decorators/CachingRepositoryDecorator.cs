using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

using StorIA.Core.Application.Common.Interfaces;
using StorIA.Core.Domain.Entities;
using StorIA.Core.Domain.Interfaces;

namespace StorIA.Infrastructure.Persistence.Decorators
{
    /// <summary>
    /// A decorator that adds Read-Through and Write-Through caching behavior to any <see cref="IRepository{T}"/>.
    /// </summary>
    /// <typeparam name="T">The entity type.</typeparam>
    /// <remarks>
    /// <para>
    /// <b>Pattern:</b>
    /// Decorator. Wraps the actual database repository.
    /// </para>
    /// <para>
    /// <b>Strategy:</b>
    /// <list type="bullet">
    /// <item><b>GetById:</b> Checks cache first. If miss, calls DB and caches result.</item>
    /// <item><b>Update/Remove:</b> Updates/Removes from DB and invalidates the cache entry.</item>
    /// </list>
    /// </para>
    /// </remarks>
    public class CachingRepositoryDecorator<T> : IRepository<T> where T : BaseEntity
    {
        private readonly IRepository<T> _decorated;
        private readonly ICacheService _cache;

        /// <summary>
        /// Initializes a new instance of the <see cref="CachingRepositoryDecorator{T}"/>.
        /// </summary>
        /// <param name="decorated">The inner repository (e.g., EF Core implementation).</param>
        /// <param name="cache">The cache service.</param>
        public CachingRepositoryDecorator(IRepository<T> decorated, ICacheService cache)
        {
            _decorated = decorated;
            _cache = cache;
        }

        /// <summary>
        /// Retrieves an entity by ID with caching.
        /// </summary>
        public async Task<T?> GetByIdAsync(Guid id)
        {
            var cacheKey = $"{typeof(T).Name}:{id}";

            // Cache Hit?
            var cachedItem = await _cache.GetAsync<T>(cacheKey);
            if (cachedItem != null)
            {
                return cachedItem;
            }

            // Cache Miss -> DB
            var item = await _decorated.GetByIdAsync(id);
            if (item != null)
            {
                // Store in cache for next time
                await _cache.SetAsync(cacheKey, item);
            }

            return item;
        }

        /// <summary>
        /// Adds a new entity.
        /// </summary>
        public async Task AddAsync(T entity)
        {
            // Write-through not strictly needed for Add unless we expect immediate read by ID.
            await _decorated.AddAsync(entity);
        }

        /// <summary>
        /// Updates an entity and invalidates its cache.
        /// </summary>
        public void Update(T entity)
        {
            _decorated.Update(entity);

            // Invalidate to ensure next read fetches fresh data
            var cacheKey = $"{typeof(T).Name}:{entity.Id}";
            _cache.InvalidateAsync(cacheKey);
        }

        /// <summary>
        /// Removes an entity and invalidates its cache.
        /// </summary>
        public void Remove(T entity)
        {
            _decorated.Remove(entity);

            var cacheKey = $"{typeof(T).Name}:{entity.Id}";
            _cache.InvalidateAsync(cacheKey);
        }

        /// <summary>
        /// Retrieves all entities (No Caching).
        /// </summary>
        public Task<IEnumerable<T>> GetAllAsync()
        {
            // Caching collections is complex due to partial updates/invalidations.
            // We delegate directly to the DB.
            return _decorated.GetAllAsync();
        }
    }
}
