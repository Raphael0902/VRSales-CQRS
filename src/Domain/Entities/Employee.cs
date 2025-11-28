/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using System;
using StorIA.Core.Domain.Attributes;
using StorIA.Core.Domain.Events;
using StorIA.Core.Domain.Events.HRM;
using StorIA.Core.Domain.Snapshots;

namespace StorIA.Core.Domain.Entities
{
    /// <summary>
    /// Represents an employee record within the organization.
    /// </summary>
    /// <remarks>
    /// Aggregate Root for Human Resources. Contains sensitive PII and financial data.
    /// </remarks>
    public class Employee : AggregateRoot
    {
        /// <summary>
        /// Identifier of the tenant.
        /// </summary>
        public Guid TenantId { get; private set; }

        /// <summary>
        /// First name.
        /// </summary>
        public string FirstName { get; private set; }

        /// <summary>
        /// Last name.
        /// </summary>
        public string LastName { get; private set; }

        /// <summary>
        /// Corporate email address.
        /// </summary>
        public string Email { get; private set; }

        /// <summary>
        /// Job title.
        /// </summary>
        public string Position { get; private set; }

        /// <summary>
        /// Current annual salary or hourly rate.
        /// </summary>
        public decimal Salary { get; private set; }

        /// <summary>
        /// Date of employment start.
        /// </summary>
        public DateTime HireDate { get; private set; }

        /// <summary>
        /// Employment status.
        /// </summary>
        public bool IsActive { get; private set; }

        /// <summary>
        /// Government ID (SSN, CPF, etc.).
        /// </summary>
        /// <remarks>Encrypted as Personally Identifiable Information (PII).</remarks>
        [Encryptable("pii")]
        public string DocumentNumber { get; private set; }

        /// <summary>
        /// Direct deposit account number.
        /// </summary>
        /// <remarks>Encrypted as Financial Data.</remarks>
        [Encryptable("financial")]
        public string BankAccountNumber { get; private set; }

        /// <summary>
        /// Private constructor for ORM.
        /// </summary>
        public Employee()
        {
            FirstName = string.Empty;
            LastName = string.Empty;
            Email = string.Empty;
            Position = string.Empty;
            DocumentNumber = string.Empty;
            BankAccountNumber = string.Empty;
        }

        /// <summary>
        /// Onboards a new employee.
        /// </summary>
        public static Employee Hire(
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
            var employee = new Employee();
            var id = Guid.NewGuid();

            employee.ApplyChange(new EmployeeHired_v1(
                id,
                tenantId,
                firstName,
                lastName,
                email,
                position,
                salary,
                hireDate,
                documentNumber,
                bankAccountNumber
            ));

            return employee;
        }

        /// <inheritdoc />
        protected override void When(IDomainEvent @event)
        {
            switch (@event)
            {
                case EmployeeHired_v1 e:
                    Id = e.AggregateId;
                    TenantId = e.TenantId;
                    FirstName = e.FirstName;
                    LastName = e.LastName;
                    Email = e.Email;
                    Position = e.Position;
                    Salary = e.Salary;
                    HireDate = e.HireDate;
                    DocumentNumber = e.DocumentNumber;
                    BankAccountNumber = e.BankAccountNumber;
                    IsActive = true;
                    break;
            }
        }

        /// <inheritdoc />
        public override Snapshot? CreateSnapshot() => null;

        /// <inheritdoc />
        public override void RestoreFromSnapshot(Snapshot? snapshot) { }
    }
}
