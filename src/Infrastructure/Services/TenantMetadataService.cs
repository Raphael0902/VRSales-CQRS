using System;
using System.Threading.Tasks;

using Microsoft.Extensions.Caching.Memory;

using StorIA.Core.Application.Common.Interfaces;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities.Aggregates;

namespace StorIA.Infrastructure.Services
{
    /// <summary>
    /// Provides low-latency access to infrequently changing tenant metadata (like Home Region)
    /// using the Cache-Aside pattern.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This service is critical for performance in the request processing pipeline, particularly for
    /// Data Residency checks which happen on every request. Direct database access here would be a bottleneck.
    /// </para>
    /// <para>
    /// <b>Cache Strategy:</b>
    /// <list type="bullet">
    /// <item><b>Hit:</b> Returns cached value.</item>
    /// <item><b>Miss:</b> Loads from DB, caches for 1 hour (sliding expiration).</item>
    /// <item><b>Miss (Not Found):</b> Caches null for 30s to prevent Cache Penetration attacks.</item>
    /// </list>
    /// </para>
    /// </remarks>
    public class TenantMetadataService : ITenantMetadataService
    {
        private readonly IMemoryCache _cache;
        private readonly IAggregateRepository<Tenant> _tenantRepository;
        private readonly MemoryCacheEntryOptions _cacheOptions = new MemoryCacheEntryOptions()
            .SetSlidingExpiration(TimeSpan.FromMinutes(5))
            .SetAbsoluteExpiration(TimeSpan.FromHours(1));

        /// <summary>
        /// Initializes a new instance of the <see cref="TenantMetadataService"/>.
        /// </summary>
        /// <param name="cache">In-memory cache provider.</param>
        /// <param name="tenantRepository">Repository to fetch tenant source of truth.</param>
        public TenantMetadataService(IMemoryCache cache, IAggregateRepository<Tenant> tenantRepository)
        {
            _cache = cache;
            _tenantRepository = tenantRepository;
        }

        /// <summary>
        /// Retrieves the home region for a specific tenant.
        /// </summary>
        /// <param name="tenantId">The unique identifier of the tenant.</param>
        /// <returns>The region code (e.g., "us-east-1") or null if the tenant does not exist.</returns>
        /// <performance>
        /// O(1) for cache hits. Database access on miss.
        /// Allocations are minimal (string reference copy).
        /// </performance>
        public async Task<string?> GetTenantHomeRegionAsync(Guid tenantId)
        {
            var cacheKey = $"tenant:{tenantId}:homeregion";

            return await _cache.GetOrCreateAsync(cacheKey, async entry =>
            {
                // DB Access - Slow Path
                var tenant = await _tenantRepository.GetByIdAsync(tenantId);
                if (tenant == null)
                {
                    // PROTECTIVE: Cache negative result briefly to mitigate DoS via random IDs.
                    entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30);
                    return null;
                }

                entry.SetOptions(_cacheOptions);
                return tenant.HomeRegion;
            });
        }
    }
}
