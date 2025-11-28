using System;

namespace StorIA.Core.Application.Common.Interfaces;

/// <summary>
/// Defines a contract for MediatR queries whose results are eligible for caching.
/// </summary>
/// <remarks>
/// This interface acts as a marker for the <see cref="Behaviors.CachingPipelineBehavior{TRequest, TResponse}"/>.
/// Any MediatR request class (typically a query) that implements this interface will be intercepted
/// by the caching pipeline. The pipeline will use the properties defined here to manage the
/// lifecycle of the query's result in the cache.
/// </remarks>
public interface ICacheableQuery
{
    /// <summary>
    /// Gets the unique key used to identify the query's result in the cache.
    /// </summary>
    /// <value>
    /// A string that must uniquely and deterministically represent the query and its parameters.
    /// </value>
    /// <remarks>
    /// A robust cache key is critical to prevent data collisions. It should be constructed from the
    /// query name and all of its variable parameters.
    /// For example, a query for a user might have a key like <c>$"user::{userId}"</c>.
    /// </remarks>
    string CacheKey { get; }

    /// <summary>
    /// Gets the absolute expiration time for the cache entry.
    /// </summary>
    /// <value>
    /// A <see cref="TimeSpan"/> indicating how long the item should be stored in the cache
    /// from the moment it is added.
    /// </value>
    /// <remarks>
    /// If this property returns <c>null</c>, the cache service's default expiration policy may be applied.
    /// Setting a specific expiration is useful for data with a known, predictable lifetime.
    /// </remarks>
    TimeSpan? Expiration { get; }
}
