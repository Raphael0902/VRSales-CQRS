/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using StorIA.Core.Domain.ReadModels;
using StorIA.Core.Domain.Events.HRM;
using StorIA.Infrastructure.Persistence.EntityFrameworkCore;
using StorIA.Infrastructure.Projections;

namespace StorIA.Core.Infrastructure.Projections.HRM
{
    public class PayrollRunCalculatedProjection : IProjection<PayrollRunCalculated_v1>
    {
        private readonly AppDbContext _dbContext;

        public PayrollRunCalculatedProjection(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task Handle(PayrollRunCalculated_v1 @event)
        {
            var payrollRun = await _dbContext.Set<PayrollRunReadModel>()
                .FirstOrDefaultAsync(pr => pr.Id == @event.AggregateId);

            if (payrollRun != null)
            {
                payrollRun.Status = StorIA.Core.Domain.Enums.PayrollRunStatus.Calculated;
                payrollRun.TotalGrossPay = @event.TotalGrossPay;
                payrollRun.TotalDeductions = @event.TotalDeductions;
                payrollRun.TotalNetPay = @event.TotalNetPay;
                payrollRun.EmployeeCount = @event.Payslips.Count;
                payrollRun.PayslipsJson = JsonSerializer.Serialize(@event.Payslips);
                payrollRun.CalculatedAt = @event.OccurredOn;
            }
        }
    }
}
