using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Storia.Analytics.Api.Features;

namespace Storia.Analytics.Api.Infrastructure
{
    /// <summary>
    /// Implements a caching behavior for the MediatR pipeline.
    /// </summary>
    /// <typeparam name="TRequest">The type of the request, which must implement <see cref="ICacheableQuery{TResponse}"/>.</typeparam>
    /// <typeparam name="TResponse">The type of the response.</typeparam>
    /// <remarks>
    /// This behavior intercepts requests marked as cacheable and checks the distributed cache before executing the handler.
    /// It uses the "Cache-Aside" pattern.
    /// </remarks>
    public class CachingPipelineBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : ICacheableQuery<TResponse>
    {
        private readonly IDistributedCache _cache;
        private readonly ILogger<CachingPipelineBehavior<TRequest, TResponse>> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="CachingPipelineBehavior{TRequest, TResponse}"/> class.
        /// </summary>
        /// <param name="cache">The distributed cache provider (e.g., Redis).</param>
        /// <param name="logger">The logger instance.</param>
        public CachingPipelineBehavior(IDistributedCache cache, ILogger<CachingPipelineBehavior<TRequest, TResponse>> logger)
        {
            _cache = cache;
            _logger = logger;
        }

        /// <summary>
        /// Handles the request by checking the cache or delegating to the next handler.
        /// </summary>
        /// <param name="request">The cacheable request.</param>
        /// <param name="next">The delegate to the next handler in the pipeline.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>The cached response or the fresh result from the handler.</returns>
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            var cacheKey = request.CacheKey;

            // CACHE LOOKUP:
            // Attempt to retrieve the value from the distributed cache.
            var cachedValue = await _cache.GetStringAsync(cacheKey, cancellationToken);
            if (cachedValue != null)
            {
                _logger.LogInformation("Cache HIT for key: {CacheKey}", cacheKey);
                try
                {
                    var deserializedObject = JsonSerializer.Deserialize<TResponse>(cachedValue);
                    if (deserializedObject is not null)
                    {
                        return deserializedObject;
                    }
                }
                catch (JsonException ex)
                {
                    _logger.LogWarning(ex, "Failed to deserialize cached value for key {CacheKey}. Treating as a cache miss.", cacheKey);
                }
            }

            _logger.LogInformation("Cache MISS for key: {CacheKey}. Executing query.", cacheKey);

            // EXECUTE HANDLER:
            // Proceed to the actual command handler to fetch fresh data.
            var response = await next();

            // CACHE STORE:
            // Store the fresh result in the cache with the specified expiration.
            var cacheOptions = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = request.CacheDuration ?? TimeSpan.FromMinutes(15)
            };

            var serializedResponse = JsonSerializer.Serialize(response);
            await _cache.SetStringAsync(cacheKey, serializedResponse, cacheOptions, cancellationToken);

            _logger.LogInformation("Stored result in cache for key: {CacheKey}", cacheKey);

            return response;
        }
    }
}
