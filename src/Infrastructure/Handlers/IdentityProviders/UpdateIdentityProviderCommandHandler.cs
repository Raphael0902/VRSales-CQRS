using System;
using System.Threading;
using System.Threading.Tasks;

using MediatR;

using StorIA.Core.Application.Common.Exceptions;
using StorIA.Core.Application.Features.IdentityProviders.Commands;
using StorIA.Core.Domain.Entities.Aggregates;

using IUnitOfWork = StorIA.Core.Domain.Interfaces.IUnitOfWork;

namespace StorIA.Infrastructure.Handlers.IdentityProviders;

/// <summary>
/// Handles updates to existing Identity Provider configurations.
/// Supports dynamic updates for both OIDC and SAML protocols.
/// </summary>
public class UpdateIdentityProviderCommandHandler : IRequestHandler<UpdateIdentityProviderCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateIdentityProviderCommandHandler"/>.
    /// </summary>
    /// <param name="unitOfWork">The persistence unit of work.</param>
    public UpdateIdentityProviderCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Processes the update command.
    /// </summary>
    /// <param name="request">The update payload containing modified settings.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <exception cref="NotFoundException">Thrown if the Identity Provider ID does not exist.</exception>
    public async Task Handle(UpdateIdentityProviderCommand request, CancellationToken cancellationToken)
    {
        var provider = await _unitOfWork.IdentityProviders.GetByIdAsync(request.Id);

        if (provider == null)
        {
            throw new NotFoundException(nameof(IdentityProvider), request.Id);
        }

        // Apply updates based on the provider's protocol type.
        // Domain logic resides in the entity methods (Encapsulation).
        if (provider.Protocol == Core.Domain.Enums.FederationProtocol.OIDC)
        {
            provider.UpdateOidcConfiguration(
                request.DisplayName,
                request.Authority,
                request.ClientId,
                request.ClientSecret,
                request.Scopes,
                request.IsEnabled);
        }
        else // SAML
        {
            provider.UpdateSamlConfiguration(
                request.DisplayName,
                request.MetadataUrl,
                request.EntityId,
                request.ClientId,
                request.ClientSecret,
                request.IsEnabled);
        }

        _unitOfWork.IdentityProviders.Update(provider);
        await _unitOfWork.CommitAsync();
    }
}
