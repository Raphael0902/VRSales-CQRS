using System;
using MediatR;

using StorIA.Core.Application.Features.IdentityProviders.Dtos;

namespace StorIA.Core.Application.Features.IdentityProviders.Queries;

/// <summary>
/// Represents a query to retrieve a single Identity Provider (IdP) configuration by its unique identifier.
/// </summary>
/// <remarks>
/// The handler for this query will fetch the specified IdP's configuration and map it to an
/// <see cref="IdentityProviderDto"/>, which omits sensitive information like the client secret.
/// </remarks>
public class GetIdentityProviderByIdQuery : IRequest<IdentityProviderDto>
{
    /// <summary>
    /// Gets or sets the unique identifier of the IdP to retrieve.
    /// </summary>
    public Guid Id { get; set; }
}
