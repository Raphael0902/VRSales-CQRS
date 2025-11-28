/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using MediatR;
using StorIA.Core.Application.Features.Manufacturing.BOMs.Commands;
using StorIA.Core.Domain.Entities;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Application.Common.Exceptions;
using StorIA.Core.Application.Common.Interfaces;

namespace StorIA.Core.Infrastructure.Handlers.Manufacturing.BOMs
{
    /// <summary>
    /// Handles the definition of a new Bill of Materials (BOM).
    /// </summary>
    public class CreateBOMCommandHandler : IRequestHandler<CreateBOMCommand, Guid>
    {
        private readonly IAggregateRepository<BillOfMaterials> _aggregateRepository;
        private readonly IUserResolverService _userResolver;

        /// <summary>
        /// Creates a handler bound to the BOM repository.
        /// </summary>
        public CreateBOMCommandHandler(IAggregateRepository<BillOfMaterials> aggregateRepository, IUserResolverService userResolver)
        {
            _aggregateRepository = aggregateRepository;
            _userResolver = userResolver;
        }

        /// <inheritdoc />
        /// <returns>The unique ID of the created BOM.</returns>
        public async Task<Guid> Handle(CreateBOMCommand request, CancellationToken cancellationToken)
        {
            var tenantId = _userResolver.GetTenantId();
            if (tenantId == Guid.Empty)
                throw new UnauthorizedAccessException("Tenant identifier is missing.");

            // Factory method ensures component list is valid (e.g., no circular references, positive quantities).
            var bom = BillOfMaterials.Create(
                tenantId,
                request.Name,
                request.Description,
                request.FinishedGoodId,
                request.QuantityProduced,
                request.Components
            );

            await _aggregateRepository.SaveAsync(bom);

            return bom.Id;
        }
    }
}
