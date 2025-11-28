using System.Collections.Generic;
using MediatR;
using StorIA.Core.Application.DTOs;

namespace StorIA.Core.Application.Features.Tenants.Queries;

/// <summary>
/// Represents a query to retrieve a list of all tenants in the system.
/// </summary>
/// <remarks>
/// This is a simple marker query used for administrative purposes to fetch all tenant records.
/// The handler will return a collection of <see cref="TenantDto"/> objects.
/// </remarks>
public class GetAllTenantsQuery : IRequest<IEnumerable<TenantDto>>
{
}
