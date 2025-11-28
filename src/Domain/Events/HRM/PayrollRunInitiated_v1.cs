/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using StorIA.Core.Domain.Attributes;

namespace StorIA.Core.Domain.Events.HRM
{
    /// <summary>
    /// Event raised when a new payroll run is initiated.
    /// </summary>
    [EventVersion(1)]
    public class PayrollRunInitiated_v1 : IDomainEvent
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
        /// Gets the start date of the pay period.
        /// </summary>
        public DateTime PayPeriodStartDate { get; set; }

        /// <summary>
        /// Gets the end date of the pay period.
        /// </summary>
        public DateTime PayPeriodEndDate { get; set; }

        /// <summary>
        /// Gets the scheduled payment date.
        /// </summary>
        public DateTime PaymentDate { get; set; }

        /// <summary>
        /// Gets the unique event identifier.
        /// </summary>
        public Guid EventId { get; set; }

        /// <summary>
        /// Gets the UTC timestamp when the event occurred.
        /// </summary>
        public DateTime OccurredOn { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="PayrollRunInitiated_v1"/> class.
        /// </summary>
        public PayrollRunInitiated_v1(
            Guid aggregateId,
            Guid tenantId,
            DateTime payPeriodStartDate,
            DateTime payPeriodEndDate,
            DateTime paymentDate)
        {
            AggregateId = aggregateId;
            TenantId = tenantId;
            PayPeriodStartDate = payPeriodStartDate;
            PayPeriodEndDate = payPeriodEndDate;
            PaymentDate = paymentDate;
            EventId = Guid.NewGuid();
            OccurredOn = DateTime.UtcNow;
        }
    }
}
