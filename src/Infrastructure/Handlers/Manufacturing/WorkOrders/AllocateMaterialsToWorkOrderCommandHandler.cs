/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using MediatR;
using StorIA.Core.Application.Features.Manufacturing.WorkOrders.Commands;
using StorIA.Core.Domain.Entities;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Application.Common.Interfaces;

namespace StorIA.Core.Infrastructure.Handlers.Manufacturing.WorkOrders
{
    /// <summary>
    /// Reserves inventory stock for a specific Work Order to prevent double-allocation.
    /// </summary>
    public class AllocateMaterialsToWorkOrderCommandHandler : IRequestHandler<AllocateMaterialsToWorkOrderCommand>
    {
        private readonly IAggregateRepository<WorkOrder> _aggregateRepository;
        private readonly IUserResolverService _userResolver;

        /// <summary>
        /// Creates a handler bound to the work order repository.
        /// </summary>
        public AllocateMaterialsToWorkOrderCommandHandler(IAggregateRepository<WorkOrder> aggregateRepository, IUserResolverService userResolver)
        {
            _aggregateRepository = aggregateRepository;
            _userResolver = userResolver;
        }

        /// <inheritdoc />
        /// <remarks>
        /// <para>
        /// <b>Pre-conditions:</b>
        /// The Work Order must exist and belong to the current tenant.
        /// </para>
        /// </remarks>
        public async Task Handle(AllocateMaterialsToWorkOrderCommand request, CancellationToken cancellationToken)
        {
            var tenantId = _userResolver.GetTenantId();
            var workOrder = await _aggregateRepository.GetByIdAsync(request.WorkOrderId);

            if (workOrder == null || workOrder.TenantId != tenantId)
                throw new ApplicationException($"WorkOrder with ID {request.WorkOrderId} not found.");

            workOrder.AllocateMaterials();

            await _aggregateRepository.SaveAsync(workOrder);
        }
    }
}
