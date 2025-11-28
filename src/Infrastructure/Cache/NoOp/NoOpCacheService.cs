using System;
using System.Threading;
using System.Threading.Tasks;

using StorIA.Core.Application.Common.Interfaces;

namespace StorIA.Infrastructure.Cache.NoOp
{
    /// <summary>
    /// A Null Object implementation of <see cref="ICacheService"/>.
    /// Used when caching is disabled in configuration to avoid null checks in consumer code.
    /// </summary>
    public class NoOpCacheService : ICacheService
    {
        /// <summary>
        /// Always returns null (Cache Miss).
        /// </summary>
        public Task<T?> GetAsync<T>(string key, CancellationToken ct = default)
        {
            return Task.FromResult<T?>(default);
        }

        /// <summary>
        /// Does nothing.
        /// </summary>
        public Task SetAsync(string key, object data, TimeSpan? absoluteExpireTime = null, CancellationToken ct = default)
        {
            return Task.CompletedTask;
        }

        /// <summary>
        /// Does nothing.
        /// </summary>
        public Task InvalidateAsync(string key, CancellationToken ct = default)
        {
            return Task.CompletedTask;
        }

        /// <summary>
        /// Does nothing.
        /// </summary>
        public Task InvalidateByPrefixAsync(string prefix, CancellationToken ct = default)
        {
            return Task.CompletedTask;
        }
    }
}
