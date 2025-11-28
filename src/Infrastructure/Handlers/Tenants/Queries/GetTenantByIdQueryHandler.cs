using System.Threading;
using System.Threading.Tasks;
using MediatR;
using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Features.Tenants.Queries;
using StorIA.Core.Application.Interfaces.Repositories;
using StorIA.Core.Domain.ReadModels;

namespace StorIA.Infrastructure.Handlers.Tenants.Queries;

/// <summary>
/// Handles the retrieval of a single tenant's details by ID.
/// Queries the read-optimized model to avoid loading the full aggregate.
/// </summary>
public class GetTenantByIdQueryHandler : IRequestHandler<GetTenantByIdQuery, TenantDto?>
{
    private readonly IReadModelRepository<TenantReadModel> _readModelRepository;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetTenantByIdQueryHandler"/>.
    /// </summary>
    public GetTenantByIdQueryHandler(IReadModelRepository<TenantReadModel> readModelRepository)
    {
        _readModelRepository = readModelRepository;
    }

    /// <summary>
    /// Executes the query.
    /// </summary>
    /// <param name="request">The query containing the Tenant ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The Tenant DTO if found; otherwise, null.</returns>
    public async Task<TenantDto?> Handle(GetTenantByIdQuery request, CancellationToken cancellationToken)
    {
        var tenant = await _readModelRepository.GetByIdAsync(request.Id);

        if (tenant == null)
        {
            return null;
        }

        return new TenantDto
        {
            Id = tenant.Id,
            Name = tenant.Name,
            Identifier = tenant.Identifier,
            IsActive = tenant.IsActive
        };
    }
}
