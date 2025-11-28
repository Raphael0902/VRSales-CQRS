using System.Threading;
using System.Threading.Tasks;

using MediatR;

using Microsoft.Extensions.Logging;

using StorIA.Core.Application.Common.Interfaces;

namespace StorIA.Core.Application.Common.Behaviors;

/// <summary>
/// Implements a cache-aside pattern as a MediatR pipeline behavior.
/// It intercepts queries that implement the <see cref="ICacheableQuery"/> interface,
/// attempting to serve them from the cache before delegating to the actual handler.
/// </summary>
/// <typeparam name="TRequest">The type of the request, which must be an <see cref="ICacheableQuery"/>.</typeparam>
/// <typeparam name="TResponse">The type of the response.</typeparam>
/// <remarks>
/// This behavior is a key component for optimizing performance by reducing database or external service calls
/// for frequently accessed, slow-changing data. It follows the cache-aside pattern:
/// 1. Check if the result for a given cache key exists in the cache.
/// 2. If it exists (cache hit), return the cached data immediately.
/// 3. If it does not exist (cache miss), proceed with the request handler to fetch the data from the source.
/// 4. After fetching, store the result in the cache before returning it.
/// This ensures that subsequent identical requests will be served from the cache until the cache entry expires.
/// </remarks>
/// <threadsafety>
/// The <see cref="Handle"/> method is thread-safe. The underlying <see cref="ICacheService"/>
/// is expected to handle concurrent requests safely.
/// </threadsafety>
public class CachingPipelineBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>, ICacheableQuery
{
    private readonly ICacheService _cache;
    private readonly ILogger<CachingPipelineBehavior<TRequest, TResponse>> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="CachingPipelineBehavior{TRequest, TResponse}"/> class.
    /// </summary>
    /// <param name="cache">The cache service implementation used for storing and retrieving cached data.</param>
    /// <param name="logger">The logger for recording cache hits, misses, and storage operations.</param>
    public CachingPipelineBehavior(ICacheService cache, ILogger<CachingPipelineBehavior<TRequest, TResponse>> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    /// <summary>
    /// Handles the request by applying the cache-aside logic.
    /// </summary>
    /// <param name="request">The incoming request, which must implement <see cref="ICacheableQuery"/>.</param>
    /// <param name="next">
    /// The delegate representing the next action in the pipeline, which is the actual request handler.
    /// </param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>
    /// A task that represents the asynchronous operation. The task result contains the response,
    /// either from the cache or from the next handler in the pipeline.
    /// </returns>
    /// <performance>
    /// In the case of a cache hit, this behavior significantly reduces latency by avoiding
    /// the cost of the downstream handler (e.g., database query). For a cache miss,
    /// it adds a small overhead of two cache operations (one read, one write).
    /// </performance>
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        // Attempt to retrieve the response from the cache using the key from the request.
        var cachedResponse = await _cache.GetAsync<TResponse>(request.CacheKey, cancellationToken);
        if (cachedResponse != null)
        {
            // Cache Hit: The data was found in the cache.
            _logger.LogInformation("CACHE HIT for key: {CacheKey}", request.CacheKey);
            return cachedResponse;
        }

        // Cache Miss: The data was not found in the cache.
        _logger.LogInformation("CACHE MISS for key: {CacheKey}. Fetching from data source.", request.CacheKey);

        // Proceed to the next handler in the pipeline to execute the actual query.
        var response = await next();

        // After receiving the response, store it in the cache if it's not null.
        if (response != null)
        {
            await _cache.SetAsync(request.CacheKey, response, request.Expiration, cancellationToken);
            _logger.LogInformation("Result for key {CacheKey} stored in cache.", request.CacheKey);
        }

        return response;
    }
}
