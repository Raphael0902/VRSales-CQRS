using System;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.Extensions.Caching.Distributed;

using StackExchange.Redis;

using StorIA.Core.Application.Common.Interfaces;

namespace StorIA.Infrastructure.Cache.Redis
{
    /// <summary>
    /// Distributed cache implementation using Redis.
    /// Supports high-availability and shared state across multiple API instances.
    /// </summary>
    public class RedisCacheService : ICacheService
    {
        private readonly IDistributedCache _distributedCache;
        private readonly IConnectionMultiplexer _redis;
        private readonly JsonSerializerOptions _jsonOptions;

        /// <summary>
        /// Initializes a new instance of the <see cref="RedisCacheService"/>.
        /// </summary>
        public RedisCacheService(IDistributedCache distributedCache, IConnectionMultiplexer redis)
        {
            _distributedCache = distributedCache;
            _redis = redis;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            };
        }

        /// <inheritdoc />
        public async Task<T?> GetAsync<T>(string key, CancellationToken ct = default)
        {
            var json = await _distributedCache.GetStringAsync(key, ct);
            return json == null ? default : JsonSerializer.Deserialize<T>(json, _jsonOptions);
        }

        /// <inheritdoc />
        public async Task SetAsync(string key, object data, TimeSpan? absoluteExpireTime = null, CancellationToken ct = default)
        {
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = absoluteExpireTime ?? TimeSpan.FromHours(1)
            };
            var json = JsonSerializer.Serialize(data, _jsonOptions);
            await _distributedCache.SetStringAsync(key, json, options, ct);
        }

        /// <inheritdoc />
        public async Task InvalidateAsync(string key, CancellationToken ct = default)
        {
            await _distributedCache.RemoveAsync(key, ct);
        }

        /// <summary>
        /// Removes all keys matching a specific prefix.
        /// </summary>
        /// <remarks>
        /// <para>
        /// <b>Performance Warning:</b>
        /// This method uses the <c>KEYS</c> command which is O(N) where N is the total number of keys in the database.
        /// It can block the Redis server. In a massive production cluster, this should be replaced with `SCAN` iteration
        /// or a tagging strategy.
        /// </para>
        /// </remarks>
        public async Task InvalidateByPrefixAsync(string prefix, CancellationToken ct = default)
        {
            var endpoints = _redis.GetEndPoints();
            // We assume a single master for simple invalidation logic.
            // In a cluster, we would need to iterate all masters.
            var server = _redis.GetServer(endpoints.First());

            // TODO: Refactor to use SCAN for non-blocking iteration.
            var keys = server.Keys(pattern: $"{prefix}*");

            var keysArray = keys.ToArray();
            if (keysArray.Length > 0)
            {
                var db = _redis.GetDatabase();
                await db.KeyDeleteAsync(keysArray);
            }
        }
    }
}
