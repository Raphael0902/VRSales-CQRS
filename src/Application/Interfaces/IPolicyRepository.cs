using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using StorIA.Core.Domain.Entities.Aggregates;
using StorIA.Core.Domain.Interfaces;

namespace StorIA.Core.Application.Interfaces;

/// <summary>
/// Defines the contract for a repository that manages Policy aggregates.
/// </summary>
public interface IPolicyRepository : IRepository<Policy>
{
    /// <summary>
    /// Finds the currently active policy for a given tenant and name.
    /// </summary>
    /// <param name="tenantId">The ID of the tenant.</param>
    /// <param name="name">The name of the policy.</param>
    /// <returns>The active policy, or null if no policy is active for that name.</returns>
    Task<Policy?> GetActivePolicyByNameAsync(Guid tenantId, string name);

    /// <summary>
    /// Lists all policies for a given tenant.
    /// </summary>
    Task<IEnumerable<Policy>> ListByTenantAsync(Guid tenantId);
}
