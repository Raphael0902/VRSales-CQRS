using System.Threading;
using System.Threading.Tasks;

using MediatR;

using StorIA.Core.Application.Common.Interfaces;
using StorIA.Core.Application.Features.IdentityProviders.Commands;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities.Aggregates;

using IUnitOfWork = StorIA.Core.Domain.Interfaces.IUnitOfWork;

namespace StorIA.Infrastructure.Handlers.IdentityProviders;

/// <summary>
/// Handles the creation of new Identity Provider configurations.
/// Supports factory creation for different protocols (OIDC, SAML).
/// </summary>
public class CreateIdentityProviderCommandHandler : IRequestHandler<CreateIdentityProviderCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserResolverService _userResolverService;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateIdentityProviderCommandHandler"/>.
    /// </summary>
    public CreateIdentityProviderCommandHandler(IUnitOfWork unitOfWork, IUserResolverService userResolverService)
    {
        _unitOfWork = unitOfWork;
        _userResolverService = userResolverService;
    }

    /// <summary>
    /// Executes the creation command.
    /// </summary>
    /// <param name="request">The command containing configuration details.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The ID of the newly created Identity Provider.</returns>
    public async Task<Guid> Handle(CreateIdentityProviderCommand request, CancellationToken cancellationToken)
    {
        var tenantId = _userResolverService.GetTenantId();

        IdentityProvider provider;

        // Use Domain Factory methods to ensure invariants are met during creation.
        if (request.Protocol == Core.Domain.Enums.FederationProtocol.OIDC)
        {
            provider = IdentityProvider.CreateOidcProvider(
                tenantId,
                request.Name,
                request.DisplayName,
                request.Authority,
                request.ClientId,
                request.ClientSecret,
                request.Scopes,
                request.IsEnabled);
        }
        else // SAML
        {
            provider = IdentityProvider.CreateSamlProvider(
                tenantId,
                request.Name,
                request.DisplayName,
                request.MetadataUrl,
                request.EntityId,
                request.ClientId,
                request.ClientSecret,
                request.IsEnabled);
        }

        await _unitOfWork.IdentityProviders.AddAsync(provider);
        await _unitOfWork.CommitAsync();

        return provider.Id;
    }
}
