using System.Threading;
using System.Threading.Tasks;

using MediatR;

using StorIA.Core.Application.Common.Exceptions;
using StorIA.Core.Application.Features.Tenants.Commands;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities.Aggregates;

namespace StorIA.Infrastructure.Handlers.Tenants
{
    /// <summary>
    /// Handles the assignment of a "Home Region" to a tenant for Data Residency compliance.
    /// </summary>
    public class AssignTenantHomeRegionCommandHandler : IRequestHandler<AssignTenantHomeRegionCommand>
    {
        private readonly IAggregateRepository<Tenant> _tenantRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="AssignTenantHomeRegionCommandHandler"/>.
        /// </summary>
        public AssignTenantHomeRegionCommandHandler(IAggregateRepository<Tenant> tenantRepository)
        {
            _tenantRepository = tenantRepository;
        }

        /// <summary>
        /// Updates the tenant aggregate with the new region.
        /// </summary>
        /// <param name="request">Command containing TenantId and Region code.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <exception cref="NotFoundException">Thrown if the tenant does not exist.</exception>
        public async Task Handle(AssignTenantHomeRegionCommand request, CancellationToken cancellationToken)
        {
            var tenant = await _tenantRepository.GetByIdAsync(request.TenantId);

            if (tenant == null)
            {
                throw new NotFoundException(nameof(Tenant), request.TenantId);
            }

            // Domain Logic: Validation of region codes happens inside the aggregate method.
            tenant.AssignHomeRegion(request.HomeRegion);

            await _tenantRepository.SaveAsync(tenant);
        }
    }
}
