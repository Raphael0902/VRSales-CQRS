/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using StorIA.Core.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StorIA.Core.Domain.ReadModels
{
    /// <summary>
    /// A denormalized read model representing a payroll run.
    /// </summary>
    /// <remarks>
    /// Aggregates data from individual payslips for reporting and dashboard display.
    /// </remarks>
    [Table("PayrollRunReadModel")]
    public class PayrollRunReadModel
    {
        /// <summary>
        /// Gets or sets the unique identifier of the payroll run.
        /// </summary>
        [Key]
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the tenant identifier.
        /// </summary>
        public Guid TenantId { get; set; }

        /// <summary>
        /// Gets or sets the start date of the pay period.
        /// </summary>
        public DateTime PayPeriodStartDate { get; set; }

        /// <summary>
        /// Gets or sets the end date of the pay period.
        /// </summary>
        public DateTime PayPeriodEndDate { get; set; }

        /// <summary>
        /// Gets or sets the scheduled payment date.
        /// </summary>
        public DateTime PaymentDate { get; set; }

        /// <summary>
        /// Gets or sets the current status of the payroll run.
        /// </summary>
        public PayrollRunStatus Status { get; set; }

        /// <summary>
        /// Gets or sets the total gross pay for all employees in this run.
        /// </summary>
        [Column(TypeName = "decimal(18, 2)")]
        public decimal TotalGrossPay { get; set; }

        /// <summary>
        /// Gets or sets the total deductions (tax, benefits, etc.) for all employees.
        /// </summary>
        [Column(TypeName = "decimal(18, 2)")]
        public decimal TotalDeductions { get; set; }

        /// <summary>
        /// Gets or sets the total net pay distributed to employees.
        /// </summary>
        [Column(TypeName = "decimal(18, 2)")]
        public decimal TotalNetPay { get; set; }

        /// <summary>
        /// Gets or sets the number of employees included in this payroll run.
        /// </summary>
        public int EmployeeCount { get; set; }

        /// <summary>
        /// Gets or sets a JSON string containing detailed payslip data.
        /// </summary>
        /// <remarks>
        /// Storing detailed data as JSON avoids the need for complex joins in simple list views.
        /// </remarks>
        public string PayslipsJson { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the timestamp when the run was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Gets or sets the timestamp when the run was last calculated.
        /// </summary>
        public DateTime? CalculatedAt { get; set; }

        /// <summary>
        /// Gets or sets the timestamp when the run was finalized.
        /// </summary>
        public DateTime? FinalizedAt { get; set; }

        /// <summary>
        /// Gets or sets the timestamp when payments were processed.
        /// </summary>
        public DateTime? PaidAt { get; set; }
    }
}
