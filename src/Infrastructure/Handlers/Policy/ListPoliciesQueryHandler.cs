using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using MediatR;

using StorIA.Core.Application.Common.Interfaces;
using StorIA.Core.Application.Common.Services;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Application.Queries.Policy;

namespace StorIA.Infrastructure.Handlers.Policy;

/// <summary>
/// Lists all policies associated with the current user's tenant.
/// </summary>
public class ListPoliciesQueryHandler : IRequestHandler<ListPoliciesQuery, IEnumerable<PolicyDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IStoriaPrincipalResolver _principalResolver;

    /// <summary>
    /// Initializes a new instance of the <see cref="ListPoliciesQueryHandler"/>.
    /// </summary>
    public ListPoliciesQueryHandler(IUnitOfWork unitOfWork, IStoriaPrincipalResolver principalResolver)
    {
        _unitOfWork = unitOfWork;
        _principalResolver = principalResolver;
    }

    /// <summary>
    /// Executes the query.
    /// </summary>
    /// <returns>A collection of Policy DTOs.</returns>
    public async Task<IEnumerable<PolicyDto>> Handle(ListPoliciesQuery request, CancellationToken cancellationToken)
    {
        var principal = _principalResolver.GetCurrentPrincipal();
        if (!principal.TenantId.HasValue)
        {
            throw new InvalidOperationException("Tenant ID is missing from principal.");
        }
        var tenantId = principal.TenantId.Value;

        var policies = await _unitOfWork.Policies.ListByTenantAsync(tenantId);

        return policies.Select(policy => new PolicyDto
        {
            Id = policy.Id,
            Name = policy.Name,
            Description = policy.Description,
            Content = policy.Content,
            Version = policy.Version,
            IsActive = policy.IsActive,
            CreatedAt = policy.CreatedAt,
            UpdatedAt = policy.UpdatedAt
        });
    }
}
