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
using StorIA.Core.Domain.ReadModels;
using StorIA.Infrastructure.Persistence.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace StorIA.Core.Infrastructure.Handlers.Manufacturing.WorkOrders
{
    /// <summary>
    /// Orchestrates the creation of a new manufacturing Work Order.
    /// </summary>
    public class CreateWorkOrderCommandHandler : IRequestHandler<CreateWorkOrderCommand, Guid>
    {
        private readonly IAggregateRepository<WorkOrder> _aggregateRepository;
        private readonly AppDbContext _dbContext;
        private readonly IUserResolverService _userResolver;

        /// <summary>
        /// Creates a handler with access to both the Write Model (Aggregate Repo) and Read Model (DbContext) for validation.
        /// </summary>
        public CreateWorkOrderCommandHandler(
            IAggregateRepository<WorkOrder> aggregateRepository,
            AppDbContext dbContext,
            IUserResolverService userResolver)
        {
            _aggregateRepository = aggregateRepository;
            _dbContext = dbContext;
            _userResolver = userResolver;
        }

        /// <inheritdoc />
        /// <remarks>
        /// <para>
        /// <b>Logic Flow:</b>
        /// 1. Validates Tenant context.
        /// 2. Verifies existence of the Bill of Materials (BOM) via Read Model.
        /// 3. Generates a sequential, human-readable Work Order Number (e.g., WO-00000042).
        /// 4. Persists the new aggregate.
        /// </para>
        /// </remarks>
        public async Task<Guid> Handle(CreateWorkOrderCommand request, CancellationToken cancellationToken)
        {
            var tenantId = _userResolver.GetTenantId();
            if (tenantId == Guid.Empty)
                throw new UnauthorizedAccessException("Tenant identifier is missing.");

            // Cross-Aggregate Validation: Ensure BOM exists.
            var bom = await _dbContext.Set<BillOfMaterialsReadModel>().AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == request.BOMId && b.TenantId == tenantId, cancellationToken);
            if (bom == null)
                throw new ApplicationException($"BOM with ID {request.BOMId} not found.");

            // Sequence Generation (Optimistic concurrency risk accepted for WO numbers)
            var lastWorkOrder = await _dbContext.Set<WorkOrderReadModel>().AsNoTracking()
                .Where(wo => wo.TenantId == tenantId)
                .OrderByDescending(wo => wo.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken);

            var nextNumber = (lastWorkOrder != null && int.TryParse(lastWorkOrder.WorkOrderNumber.Replace("WO-", ""), out var lastNum)) ? lastNum + 1 : 1;
            var workOrderNumber = $"WO-{nextNumber:D8}";

            var workOrder = WorkOrder.Create(
                tenantId,
                workOrderNumber,
                request.BOMId,
                bom.FinishedGoodId,
                request.QuantityToProduce,
                request.DueDate,
                request.SalesOrderId
            );

            await _aggregateRepository.SaveAsync(workOrder);

            return workOrder.Id;
        }
    }
}
