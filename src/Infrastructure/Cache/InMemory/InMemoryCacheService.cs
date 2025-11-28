using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.Extensions.Caching.Memory;

using StorIA.Core.Application.Common.Interfaces;

namespace StorIA.Infrastructure.Cache.InMemory
{
    /// <summary>
    /// Provides an in-memory implementation of the <see cref="ICacheService"/>.
    /// Suitable for single-instance deployments or local development.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Memory Management:</b>
    /// Uses <see cref="IMemoryCache"/> for item storage.
    /// Uses a secondary <see cref="ConcurrentDictionary{TKey,TValue}"/> to track keys for prefix-based invalidation,
    /// which is not natively supported by <see cref="IMemoryCache"/>.
    /// </para>
    /// <para>
    /// <b>Consistency:</b>
    /// Since this cache is local to the process, it will become inconsistent in a multi-instance (web farm) environment.
    /// Use Redis for distributed scenarios.
    /// </para>
    /// </remarks>
    public class InMemoryCacheService : ICacheService
    {
        private readonly IMemoryCache _memoryCache;
        // Tracks keys to enable pattern-based removal (Prefix Invalidation).
        // Warning: This collection grows indefinitely if keys expire naturally in IMemoryCache but aren't removed here.
        // A clean-up job would be required for a long-running robust implementation.
        private readonly ConcurrentDictionary<string, byte> _keys;

        /// <summary>
        /// Initializes a new instance of the <see cref="InMemoryCacheService"/>.
        /// </summary>
        public InMemoryCacheService(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
            _keys = new ConcurrentDictionary<string, byte>();
        }

        /// <inheritdoc />
        public Task<T?> GetAsync<T>(string key, CancellationToken ct = default)
        {
            _memoryCache.TryGetValue(key, out T? value);
            return Task.FromResult(value);
        }

        /// <inheritdoc />
        public Task SetAsync(string key, object data, TimeSpan? absoluteExpireTime = null, CancellationToken ct = default)
        {
            var options = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = absoluteExpireTime ?? TimeSpan.FromHours(1)
            };

            _memoryCache.Set(key, data, options);
            _keys.TryAdd(key, 0);
            return Task.CompletedTask;
        }

        /// <inheritdoc />
        public Task InvalidateAsync(string key, CancellationToken ct = default)
        {
            _memoryCache.Remove(key);
            _keys.TryRemove(key, out _);
            return Task.CompletedTask;
        }

        /// <inheritdoc />
        public Task InvalidateByPrefixAsync(string prefix, CancellationToken ct = default)
        {
            // Linear scan of keys. Efficient enough for in-memory datasets < 100k items.
            var keysToRemove = _keys.Keys.Where(k => k.StartsWith(prefix)).ToList();
            foreach (var key in keysToRemove)
            {
                _memoryCache.Remove(key);
                _keys.TryRemove(key, out _);
            }
            return Task.CompletedTask;
        }
    }
}
