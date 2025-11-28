/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using StorIA.Core.Domain.Attributes;
using StorIA.Core.Domain.Entities.HRM;

namespace StorIA.Core.Domain.Events.HRM
{
    /// <summary>
    /// Event raised when payroll calculations are completed for a run.
    /// </summary>
    [EventVersion(1)]
    public class PayrollRunCalculated_v1 : IDomainEvent
    {
        /// <summary>
        /// Gets the unique identifier of the payroll run.
        /// </summary>
        public Guid AggregateId { get; set; }

        /// <summary>
        /// Gets the list of calculated payslips.
        /// </summary>
        public List<Payslip> Payslips { get; set; }

        /// <summary>
        /// Gets the total gross pay for this run.
        /// </summary>
        public decimal TotalGrossPay { get; set; }

        /// <summary>
        /// Gets the total deductions for this run.
        /// </summary>
        public decimal TotalDeductions { get; set; }

        /// <summary>
        /// Gets the total net pay for this run.
        /// </summary>
        public decimal TotalNetPay { get; set; }

        /// <summary>
        /// Gets the unique event identifier.
        /// </summary>
        public Guid EventId { get; set; }

        /// <summary>
        /// Gets the UTC timestamp when the event occurred.
        /// </summary>
        public DateTime OccurredOn { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="PayrollRunCalculated_v1"/> class.
        /// </summary>
        public PayrollRunCalculated_v1(Guid aggregateId, List<Payslip> payslips)
        {
            AggregateId = aggregateId;
            Payslips = payslips;
            TotalGrossPay = payslips.Sum(p => p.GrossSalary);
            TotalDeductions = payslips.Sum(p => p.TotalDeductions);
            TotalNetPay = payslips.Sum(p => p.NetPay);
            EventId = Guid.NewGuid();
            OccurredOn = DateTime.UtcNow;
        }
    }
}
