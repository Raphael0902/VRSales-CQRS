/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using MediatR;
using StorIA.Core.Application.Features.HRM.Payroll.Commands;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Infrastructure.Handlers.HRM.Payroll
{
    /// <summary>
    /// Initiates a new payroll run for the tenant.
    /// </summary>
    public class InitiatePayrollRunCommandHandler : IRequestHandler<InitiatePayrollRunCommand, Guid>
    {
        private readonly IAggregateRepository<PayrollRun> _aggregateRepository;
        private readonly IUserResolverService _userResolver;

        /// <summary>
        /// Initializes a new instance of the <see cref="InitiatePayrollRunCommandHandler"/>.
        /// </summary>
        public InitiatePayrollRunCommandHandler(IAggregateRepository<PayrollRun> aggregateRepository, IUserResolverService userResolver)
        {
            _aggregateRepository = aggregateRepository;
            _userResolver = userResolver;
        }

        /// <summary>
        /// Handles the command to start a payroll period.
        /// </summary>
        /// <returns>The ID of the created PayrollRun aggregate.</returns>
        public async Task<Guid> Handle(InitiatePayrollRunCommand request, CancellationToken cancellationToken)
        {
            var tenantId = _userResolver.GetTenantId();

            var payrollRun = PayrollRun.Initiate(
                tenantId,
                request.PayPeriodStartDate,
                request.PayPeriodEndDate,
                request.PaymentDate
            );

            await _aggregateRepository.SaveAsync(payrollRun);

            return payrollRun.Id;
        }
    }
}
