using StorIA.Core.Domain.Entities.Aggregates;

namespace StorIA.Core.Domain.Interfaces.Repositories;

/// <summary>
/// Defines the specific repository contract for <see cref="IdentityProvider"/> entities.
/// </summary>
public interface IIdentityProviderRepository : IRepository<IdentityProvider>
{
    /// <summary>
    /// Retrieves all identity providers configured for a specific tenant.
    /// </summary>
    /// <param name="tenantId">The unique identifier of the tenant.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains a collection of identity providers for the specified tenant.
    /// </returns>
    Task<IEnumerable<IdentityProvider>> GetByTenantIdAsync(Guid tenantId);
}
