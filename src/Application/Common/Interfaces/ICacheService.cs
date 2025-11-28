using System;
using System.Threading;
using System.Threading.Tasks;

namespace StorIA.Core.Application.Common.Interfaces
{
    /// <summary>
    /// Defines a generic contract for a caching service, abstracting the underlying implementation
    /// (e.g., Redis, In-Memory).
    /// </summary>
    /// <remarks>
    /// This interface provides a standard set of caching operations (Get, Set, Invalidate)
    /// to be used throughout the application. By depending on this abstraction, the application
    /// remains decoupled from a specific caching technology, allowing for easier testing and
    /// flexibility in deployment. Implementations are expected to handle serialization and
    /// deserialization of cached objects.
    /// </remarks>
    public interface ICacheService
    {
        /// <summary>
        /// Asynchronously retrieves an item from the cache.
        /// </summary>
        /// <typeparam name="T">The type of the object to retrieve.</typeparam>
        /// <param name="key">
        /// The unique key identifying the item in the cache.
        /// Pre-condition: Must not be null or empty.
        /// </param>
        /// <param name="ct">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains the deserialized
        /// object from the cache, or <c>default(T)</c> (typically null for reference types) if the key is not found.
        /// </returns>
        Task<T?> GetAsync<T>(string key, CancellationToken ct = default);

        /// <summary>
        /// Asynchronously adds an item to the cache or updates an existing one.
        /// </summary>
        /// <param name="key">
        /// The unique key to associate with the item.
        /// Pre-condition: Must not be null or empty.
        /// </param>
        /// <param name="data">
        /// The object to be stored in the cache. The object will be serialized by the implementation.
        /// Pre-condition: Must not be null.
        /// </param>
        /// <param name="absoluteExpireTime">
        /// An optional <see cref="TimeSpan"/> after which the cache entry will be automatically removed.
        /// If null, the cache's default expiration policy may be used.
        /// </param>
        /// <param name="ct">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task SetAsync(string key, object data, TimeSpan? absoluteExpireTime = null, CancellationToken ct = default);

        /// <summary>
        /// Asynchronously removes an item from the cache.
        /// </summary>
        /// <param name="key">
        /// The key of the item to remove.
        /// Pre-condition: Must not be null or empty.
        /// </param>
        /// <param name="ct">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>
        /// A task that represents the asynchronous operation.
        /// The operation is considered successful even if the key does not exist in the cache.
        /// </returns>
        Task InvalidateAsync(string key, CancellationToken ct = default);

        /// <summary>
        /// Asynchronously removes all items from the cache where the key starts with the specified prefix.
        /// </summary>
        /// <param name="prefix">
        /// The key prefix to match for invalidation.
        /// Pre-condition: Must not be null or empty.
        /// </param>
        /// <param name="ct">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        /// <performance>
        /// This can be an expensive operation, especially in distributed caches like Redis, as it
        /// may require scanning the entire keyspace. Use with caution and prefer managing related
        /// keys in a way that allows for more targeted invalidation (e.g., using Redis sets).
        /// </performance>
        Task InvalidateByPrefixAsync(string prefix, CancellationToken ct = default);
    }
}
