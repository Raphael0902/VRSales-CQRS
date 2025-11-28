using System;
using System.Threading.Tasks;

using StorIA.Core.Application.Common.Interfaces;
using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Interfaces;

namespace StorIA.Infrastructure.Services
{
    /// <summary>
    /// Implements the <see cref="IJitProvisioningService"/> to handle the temporary storage of
    /// user provisioning data during the Just-In-Time (JIT) authentication flow.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Flow:</b>
    /// <list type="number">
    /// <item>Identity Provider (e.g., SAML) authenticates the user.</item>
    /// <item>Handler extracts claims but cannot create the user immediately due to architectural constraints (e.g., inside a callback).</item>
    /// <item>This service stores the raw provisioning info in a distributed cache with a short TTL.</item>
    /// <item>The client is redirected to a provisioning endpoint with a key.</item>
    /// <item>The endpoint retrieves the info using this service and creates the user.</item>
    /// </list>
    /// </para>
    /// </remarks>
    public class JitProvisioningService : IJitProvisioningService
    {
        private readonly ICacheService _cache;

        // Security constant: Short TTL to minimize attack window for token replay/hijacking.
        private static readonly TimeSpan ProvisioningKeyTtl = TimeSpan.FromMinutes(5);

        /// <summary>
        /// Initializes a new instance of the <see cref="JitProvisioningService"/>.
        /// </summary>
        /// <param name="cache">The distributed cache service.</param>
        public JitProvisioningService(ICacheService cache)
        {
            _cache = cache;
        }

        /// <summary>
        /// Securely stores the provisioning information and returns a unique key for retrieval.
        /// </summary>
        /// <param name="info">The provisioning data DTO.</param>
        /// <returns>A unique, random string key.</returns>
        public async Task<string> StoreProvisioningInfoAsync(JitProvisioningInfo info)
        {
            var key = Guid.NewGuid().ToString();
            // Store with a strict expiration policy.
            await _cache.SetAsync(key, info, ProvisioningKeyTtl);
            return key;
        }

        /// <summary>
        /// Retrieves and invalidates (consumes) the provisioning information.
        /// </summary>
        /// <param name="key">The unique key provided during storage.</param>
        /// <returns>The provisioning info if found; otherwise, null.</returns>
        /// <remarks>
        /// This method implements a "read-once" pattern. The data is deleted from the cache
        /// immediately after retrieval to prevent reuse.
        /// </remarks>
        public async Task<JitProvisioningInfo?> RetrieveProvisioningInfoAsync(string key)
        {
            var info = await _cache.GetAsync<JitProvisioningInfo>(key);
            if (info != null)
            {
                // CRITICAL: Invalidate immediately to ensure one-time use.
                await _cache.InvalidateAsync(key);
            }
            return info;
        }
    }
}
