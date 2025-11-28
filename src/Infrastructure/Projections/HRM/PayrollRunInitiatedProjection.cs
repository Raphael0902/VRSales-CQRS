/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using StorIA.Core.Domain.ReadModels;
using StorIA.Core.Domain.Events.HRM;
using StorIA.Infrastructure.Persistence.EntityFrameworkCore;
using StorIA.Infrastructure.Projections;

namespace StorIA.Core.Infrastructure.Projections.HRM
{
    public class PayrollRunInitiatedProjection : IProjection<PayrollRunInitiated_v1>
    {
        private readonly AppDbContext _dbContext;

        public PayrollRunInitiatedProjection(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task Handle(PayrollRunInitiated_v1 @event)
        {
            var readModel = new PayrollRunReadModel
            {
                Id = @event.AggregateId,
                TenantId = @event.TenantId,
                PayPeriodStartDate = @event.PayPeriodStartDate,
                PayPeriodEndDate = @event.PayPeriodEndDate,
                PaymentDate = @event.PaymentDate,
                Status = StorIA.Core.Domain.Enums.PayrollRunStatus.Draft,
                CreatedAt = @event.OccurredOn
            };

            _dbContext.Set<PayrollRunReadModel>().Add(readModel);
            await Task.CompletedTask;
        }
    }
}
