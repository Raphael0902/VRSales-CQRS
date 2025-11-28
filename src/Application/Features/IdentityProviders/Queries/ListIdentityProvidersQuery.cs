using System.Collections.Generic;
using MediatR;

using StorIA.Core.Application.Features.IdentityProviders.Dtos;

namespace StorIA.Core.Application.Features.IdentityProviders.Queries;

/// <summary>
/// Represents a query to retrieve a list of all configured Identity Providers (IdPs).
/// </summary>
/// <remarks>
/// This is a marker query that takes no parameters. The handler will fetch all IdP
/// configurations and map them to a collection of <see cref="IdentityProviderDto"/> objects.
/// </remarks>
public class ListIdentityProvidersQuery : IRequest<IEnumerable<IdentityProviderDto>>
{
}
