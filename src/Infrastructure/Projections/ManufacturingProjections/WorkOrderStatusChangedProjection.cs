/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using Microsoft.EntityFrameworkCore;
using StorIA.Core.Domain.ReadModels;
using StorIA.Core.Domain.Events.Manufacturing;
using StorIA.Infrastructure.Persistence.EntityFrameworkCore;
using StorIA.Infrastructure.Projections;

namespace StorIA.Core.Infrastructure.Projections.ManufacturingProjections
{
    public class WorkOrderStatusChangedProjection : IProjection<WorkOrderStatusChanged_v1>
    {
        private readonly AppDbContext _dbContext;

        public WorkOrderStatusChangedProjection(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task Handle(WorkOrderStatusChanged_v1 @event)
        {
            var workOrder = await _dbContext.Set<WorkOrderReadModel>()
                .FirstOrDefaultAsync(wo => wo.Id == @event.AggregateId);

            if (workOrder != null)
            {
                workOrder.Status = @event.NewStatus;
                if (@event.NewStatus == Core.Domain.Enums.WorkOrderStatus.Completed)
                {
                    workOrder.CompletedAt = @event.OccurredOn;
                }
            }
        }
    }
}
