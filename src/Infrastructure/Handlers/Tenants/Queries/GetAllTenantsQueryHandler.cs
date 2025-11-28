using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Features.Tenants.Queries;
using StorIA.Core.Application.Interfaces.Repositories;
using StorIA.Core.Domain.ReadModels;

namespace StorIA.Infrastructure.Handlers.Tenants.Queries;

/// <summary>
/// Retrieves a list of all tenants in the system.
/// </summary>
public class GetAllTenantsQueryHandler : IRequestHandler<GetAllTenantsQuery, IEnumerable<TenantDto>>
{
    private readonly IReadModelRepository<TenantReadModel> _readModelRepository;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetAllTenantsQueryHandler"/>.
    /// </summary>
    public GetAllTenantsQueryHandler(IReadModelRepository<TenantReadModel> readModelRepository)
    {
        _readModelRepository = readModelRepository;
    }

    /// <summary>
    /// Executes the query.
    /// </summary>
    /// <param name="request">The empty query request.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A collection of all tenants.</returns>
    public async Task<IEnumerable<TenantDto>> Handle(GetAllTenantsQuery request, CancellationToken cancellationToken)
    {
        // Retrieve all tenants (predicate is always true).
        // Note: In a production system with thousands of tenants, pagination should be enforced.
        var tenants = await _readModelRepository.FindAsync(t => true);

        return tenants.Select(tenant => new TenantDto
        {
            Id = tenant.Id,
            Name = tenant.Name,
            Identifier = tenant.Identifier,
            IsActive = tenant.IsActive
        });
    }
}
