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
    public class EmployeeHiredProjection : IProjection<EmployeeHired_v1>
    {
        private readonly AppDbContext _dbContext;

        public EmployeeHiredProjection(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task Handle(EmployeeHired_v1 @event)
        {
            var readModel = new EmployeeReadModel
            {
                Id = @event.AggregateId,
                TenantId = @event.TenantId,
                FirstName = @event.FirstName,
                LastName = @event.LastName,
                Email = @event.Email,
                Position = @event.Position,
                Salary = @event.Salary,
                HireDate = @event.HireDate,
                IsActive = true,
                CreatedAt = @event.OccurredOn,
                UpdatedAt = @event.OccurredOn
            };

            _dbContext.Set<EmployeeReadModel>().Add(readModel);
            await Task.CompletedTask;
        }
    }
}
