/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using System;
using System.Collections.Generic;

namespace StorIA.Core.Domain.Entities.HRM
{
    /// <summary>
    /// Represents a computed payslip for an employee.
    /// </summary>
    /// <remarks>
    /// This is a Value Object within the <see cref="PayrollRun"/> aggregate.
    /// </remarks>
    public class Payslip
    {
        /// <summary>
        /// Foreign key referencing the employee.
        /// </summary>
        public Guid EmployeeId { get; private set; }

        /// <summary>
        /// Total salary before deductions.
        /// </summary>
        public decimal GrossSalary { get; private set; }

        /// <summary>
        /// Total amount deducted (taxes, etc).
        /// </summary>
        public decimal TotalDeductions { get; private set; }

        /// <summary>
        /// Final amount to be paid.
        /// </summary>
        public decimal NetPay { get; private set; }

        /// <summary>
        /// Breakdown of pay components.
        /// </summary>
        public List<PayslipItem> Items { get; private set; }

        /// <summary>
        /// Private constructor for serialization.
        /// </summary>
        private Payslip() { Items = new List<PayslipItem>(); }

        /// <summary>
        /// Creates a new payslip.
        /// </summary>
        public Payslip(Guid employeeId, decimal grossSalary, decimal totalDeductions, decimal netPay, List<PayslipItem> items)
        {
            EmployeeId = employeeId;
            GrossSalary = grossSalary;
            TotalDeductions = totalDeductions;
            NetPay = netPay;
            Items = items;
        }
    }

    /// <summary>
    /// A line item on a payslip.
    /// </summary>
    public class PayslipItem
    {
        /// <summary>
        /// Description of the component (e.g., "Base Salary", "Income Tax").
        /// </summary>
        public string Description { get; private set; }

        /// <summary>
        /// Monetary value.
        /// </summary>
        public decimal Amount { get; private set; }

        /// <summary>
        /// Indicates if this item reduces the net pay.
        /// </summary>
        public bool IsDeduction { get; private set; }

        /// <summary>
        /// Private constructor for serialization.
        /// </summary>
        private PayslipItem() { Description = string.Empty; }

        /// <summary>
        /// Creates a new payslip item.
        /// </summary>
        public PayslipItem(string description, decimal amount, bool isDeduction)
        {
            Description = description;
            Amount = amount;
            IsDeduction = isDeduction;
        }
    }
}
