/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using MediatR;
using StorIA.Core.Application.Features.HRM.Employees.Commands;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Infrastructure.Handlers.HRM.Employees
{
    /// <summary>
    /// Orchestrates the employee hiring process.
    /// </summary>
    public class HireEmployeeCommandHandler : IRequestHandler<HireEmployeeCommand, Guid>
    {
        private readonly IAggregateRepository<Employee> _aggregateRepository;
        private readonly IUserResolverService _userResolver;

        /// <summary>
        /// Initializes a new instance of the <see cref="HireEmployeeCommandHandler"/>.
        /// </summary>
        public HireEmployeeCommandHandler(IAggregateRepository<Employee> aggregateRepository, IUserResolverService userResolver)
        {
            _aggregateRepository = aggregateRepository;
            _userResolver = userResolver;
        }

        /// <summary>
        /// Creates a new Employee aggregate.
        /// </summary>
        /// <param name="request">Command containing employee details.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The ID of the newly created employee.</returns>
        public async Task<Guid> Handle(HireEmployeeCommand request, CancellationToken cancellationToken)
        {
            var tenantId = _userResolver.GetTenantId();

            // Factory method enforces invariants (e.g., email format, non-negative salary)
            var employee = Employee.Hire(
                tenantId,
                request.FirstName,
                request.LastName,
                request.Email,
                request.Position,
                request.Salary,
                request.HireDate,
                request.DocumentNumber,
                request.BankAccountNumber
            );

            await _aggregateRepository.SaveAsync(employee);

            return employee.Id;
        }
    }
}
