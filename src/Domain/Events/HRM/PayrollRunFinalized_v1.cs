/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using StorIA.Core.Domain.Attributes;

namespace StorIA.Core.Domain.Events.HRM
{
    /// <summary>
    /// Event raised when a payroll run is finalized and locked.
    /// </summary>
    [EventVersion(1)]
    public class PayrollRunFinalized_v1 : IDomainEvent
    {
        /// <summary>
        /// Gets the unique identifier of the payroll run.
        /// </summary>
        public Guid AggregateId { get; set; }

        /// <summary>
        /// Gets the tenant identifier.
        /// </summary>
        public Guid TenantId { get; set; }

        /// <summary>
        /// Gets the scheduled payment date.
        /// </summary>
        public DateTime PaymentDate { get; set; }

        /// <summary>
        /// Gets the final total net pay.
        /// </summary>
        public decimal TotalNetPay { get; set; }

        /// <summary>
        /// Gets the number of employees included in the run.
        /// </summary>
        public int EmployeeCount { get; set; }

        /// <summary>
        /// Gets the unique event identifier.
        /// </summary>
        public Guid EventId { get; set; }

        /// <summary>
        /// Gets the UTC timestamp when the event occurred.
        /// </summary>
        public DateTime OccurredOn { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="PayrollRunFinalized_v1"/> class.
        /// </summary>
        public PayrollRunFinalized_v1(Guid aggregateId, Guid tenantId, DateTime paymentDate, decimal totalNetPay, int employeeCount)
        {
            AggregateId = aggregateId;
            TenantId = tenantId;
            PaymentDate = paymentDate;
            TotalNetPay = totalNetPay;
            EmployeeCount = employeeCount;
            EventId = Guid.NewGuid();
            OccurredOn = DateTime.UtcNow;
        }
    }
}
