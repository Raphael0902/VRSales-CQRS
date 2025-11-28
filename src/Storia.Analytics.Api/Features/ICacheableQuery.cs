using System;
using MediatR;

namespace Storia.Analytics.Api.Features;

/// <summary>
/// Defines a contract for MediatR queries that support result caching.
/// </summary>
/// <typeparam name="TResponse">The type of the response returned by the query.</typeparam>
/// <remarks>
/// Queries implementing this interface are intercepted by the caching pipeline behavior.
/// The implementation must ensure that the <see cref="CacheKey"/> is unique for the combination of query parameters.
/// </remarks>
public interface ICacheableQuery<out TResponse> : IRequest<TResponse>
{
    /// <summary>
    /// Gets the unique key used to store and retrieve the query result from the cache.
    /// </summary>
    /// <value>
    /// A string that uniquely identifies the query instance (e.g., "Headcount:Dept=IT:Loc=NY").
    /// </value>
    string CacheKey { get; }

    /// <summary>
    /// Gets the duration for which the query result should be cached.
    /// </summary>
    /// <value>
    /// A <see cref="TimeSpan"/> representing the TTL (Time To Live).
    /// If null, the default system cache duration is applied.
    /// </value>
    TimeSpan? CacheDuration { get; }
}
