using System.Threading;
using System.Threading.Tasks;

using MediatR;

using StorIA.Core.Application.Common.Exceptions;
using StorIA.Core.Application.Features.IdentityProviders.Dtos;
using StorIA.Core.Application.Features.IdentityProviders.Queries;
using StorIA.Core.Domain.Entities.Aggregates;
using StorIA.Infrastructure.Handlers.IdentityProviders.Mappings;

using IUnitOfWork = StorIA.Core.Domain.Interfaces.IUnitOfWork;

namespace StorIA.Infrastructure.Handlers.IdentityProviders;

/// <summary>
/// Retrieves a specific Identity Provider configuration by its unique identifier.
/// </summary>
public class GetIdentityProviderByIdQueryHandler : IRequestHandler<GetIdentityProviderByIdQuery, IdentityProviderDto>
{
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetIdentityProviderByIdQueryHandler"/>.
    /// </summary>
    public GetIdentityProviderByIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Executes the query.
    /// </summary>
    /// <param name="request">The query containing the ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The DTO representation of the Identity Provider.</returns>
    /// <exception cref="NotFoundException">Thrown if no provider is found with the given ID.</exception>
    public async Task<IdentityProviderDto> Handle(GetIdentityProviderByIdQuery request, CancellationToken cancellationToken)
    {
        var provider = await _unitOfWork.IdentityProviders.GetByIdAsync(request.Id);

        if (provider == null)
        {
            throw new NotFoundException(nameof(IdentityProvider), request.Id);
        }

        // Map domain entity to DTO using the static mapper.
        return IdentityProviderMapping.ToDto(provider)!;
    }
}
