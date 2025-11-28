/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using System;
using MediatR;

namespace StorIA.Core.Application.Features.HRM.Employees.Commands
{
    /// <summary>
    /// Represents a command to hire a new employee and create their record in the system.
    /// </summary>
    /// <remarks>
    /// This command encapsulates all the necessary information to onboard a new employee.
    /// The handler for this command will create a new employee entity, along with related
    /// records (like their user account), and persist them. It returns the unique ID of the new employee.
    /// </remarks>
    public class HireEmployeeCommand : IRequest<Guid>
    {
        /// <summary>Gets or sets the first name of the employee.</summary>
        public string FirstName { get; set; } = string.Empty;

        /// <summary>Gets or sets the last name of the employee.</summary>
        public string LastName { get; set; } = string.Empty;

        /// <summary>Gets or sets the employee's personal email address.</summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>Gets or sets the job title or position of the employee.</summary>
        public string Position { get; set; } = string.Empty;

        /// <summary>Gets or sets the employee's salary.</summary>
        public decimal Salary { get; set; }

        /// <summary>Gets or sets the date the employee was hired.</summary>
        public DateTime HireDate { get; set; }

        /// <summary>Gets or sets the employee's official document number (e.g., social security number).</summary>
        public string DocumentNumber { get; set; } = string.Empty;

        /// <summary>Gets or sets the employee's bank account number for payroll.</summary>
        public string BankAccountNumber { get; set; } = string.Empty;
    }
}
