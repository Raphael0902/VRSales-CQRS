using System;
using System.Threading.Tasks;

namespace StorIA.Core.Application.Common.Interfaces
{
    /// <summary>
    /// Defines a contract for a high-performance service that provides fast access to tenant metadata.
    /// </summary>
    /// <remarks>
    /// This service is a critical component in a multi-tenant, geo-distributed architecture. It is responsible
    /// for resolving tenant-specific configuration, such as the tenant's "home region," which is essential
    /// for data residency and routing decisions.
    ///
    /// Implementations are expected to be highly optimized for read performance, typically employing a
    /// cache-aside pattern. The data is fetched from a master source (like a database) on a cache miss
    /// and then stored in a fast, local cache (e.g., in-memory or Redis) for subsequent requests.
    /// This minimizes latency for frequent metadata lookups.
    /// </remarks>
    public interface ITenantMetadataService
    {
        /// <summary>
        /// Asynchronously gets the designated home region for a specified tenant.
        /// </summary>
        /// <param name="tenantId">The unique identifier of the tenant.</param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains the home region string
        /// (e.g., "us-east-1", "eu-west-2") for the tenant. The result will be <c>null</c> if the tenant
        /// identifier is not found or does not have a home region assigned.
        /// </returns>
        /// <performance>
        /// This method is designed to be a hot path and must be extremely fast. Calls should almost
        /// always be served from a local cache. A cache miss will result in a call to the underlying
        /// persistent data store.
        /// </performance>
        Task<string?> GetTenantHomeRegionAsync(Guid tenantId);
    }
}
