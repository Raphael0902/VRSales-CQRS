/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using StorIA.Core.Domain.Attributes;

namespace StorIA.Core.Domain.Events.HRM
{
    /// <summary>
    /// Event raised when a new employee is hired.
    /// </summary>
    [EventVersion(1)]
    public class EmployeeHired_v1 : IDomainEvent
    {
        /// <summary>
        /// Gets the unique identifier of the employee.
        /// </summary>
        public Guid AggregateId { get; set; }

        /// <summary>
        /// Gets the tenant identifier.
        /// </summary>
        public Guid TenantId { get; set; }

        /// <summary>
        /// Gets the first name of the employee.
        /// </summary>
        public string FirstName { get; set; }

        /// <summary>
        /// Gets the last name of the employee.
        /// </summary>
        public string LastName { get; set; }

        /// <summary>
        /// Gets the email address of the employee.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Gets the job title or position.
        /// </summary>
        public string Position { get; set; }

        /// <summary>
        /// Gets the starting salary.
        /// </summary>
        public decimal Salary { get; set; }

        /// <summary>
        /// Gets the date of hiring.
        /// </summary>
        public DateTime HireDate { get; set; }

        /// <summary>
        /// Gets the identification document number (e.g., SSN, CPF).
        /// </summary>
        /// <remarks>Sensitive data; ensure encryption at rest.</remarks>
        public string DocumentNumber { get; set; }

        /// <summary>
        /// Gets the bank account number for payroll.
        /// </summary>
        /// <remarks>Sensitive data; ensure encryption at rest.</remarks>
        public string BankAccountNumber { get; set; }

        /// <summary>
        /// Gets the unique event identifier.
        /// </summary>
        public Guid EventId { get; set; }

        /// <summary>
        /// Gets the UTC timestamp when the event occurred.
        /// </summary>
        public DateTime OccurredOn { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="EmployeeHired_v1"/> class.
        /// </summary>
        public EmployeeHired_v1(
            Guid aggregateId,
            Guid tenantId,
            string firstName,
            string lastName,
            string email,
            string position,
            decimal salary,
            DateTime hireDate,
            string documentNumber,
            string bankAccountNumber)
        {
            AggregateId = aggregateId;
            TenantId = tenantId;
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Position = position;
            Salary = salary;
            HireDate = hireDate;
            DocumentNumber = documentNumber;
            BankAccountNumber = bankAccountNumber;
            EventId = Guid.NewGuid();
            OccurredOn = DateTime.UtcNow;
        }
    }
}
