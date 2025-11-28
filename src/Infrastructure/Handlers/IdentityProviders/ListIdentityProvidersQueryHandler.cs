using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using MediatR;

using StorIA.Core.Application.Common.Interfaces;
using StorIA.Core.Application.Features.IdentityProviders.Dtos;
using StorIA.Core.Application.Features.IdentityProviders.Queries;
using StorIA.Core.Application.Interfaces;
using StorIA.Infrastructure.Handlers.IdentityProviders.Mappings;

using IUnitOfWork = StorIA.Core.Domain.Interfaces.IUnitOfWork;

namespace StorIA.Infrastructure.Handlers.IdentityProviders;

/// <summary>
/// Retrieves all Identity Providers configured for the current tenant.
/// </summary>
public class ListIdentityProvidersQueryHandler : IRequestHandler<ListIdentityProvidersQuery, IEnumerable<IdentityProviderDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserResolverService _userResolverService;

    /// <summary>
    /// Initializes a new instance of the <see cref="ListIdentityProvidersQueryHandler"/>.
    /// </summary>
    public ListIdentityProvidersQueryHandler(IUnitOfWork unitOfWork, IUserResolverService userResolverService)
    {
        _unitOfWork = unitOfWork;
        _userResolverService = userResolverService;
    }

    /// <summary>
    /// Executes the query.
    /// </summary>
    /// <param name="request">The empty query object.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A collection of Identity Provider DTOs.</returns>
    /// <remarks>
    /// <para>
    /// <b>Security:</b>
    /// Implicitly filters by the current user's Tenant ID via the <see cref="IUserResolverService"/>.
    /// Users cannot list providers belonging to other tenants.
    /// </para>
    /// </remarks>
    public async Task<IEnumerable<IdentityProviderDto>> Handle(ListIdentityProvidersQuery request, CancellationToken cancellationToken)
    {
        var tenantId = _userResolverService.GetTenantId();
        var providers = await _unitOfWork.IdentityProviders.GetByTenantIdAsync(tenantId);

        // Transform to DTOs
        return providers.Select(IdentityProviderMapping.ToDto).Where(dto => dto != null)!;
    }
}
