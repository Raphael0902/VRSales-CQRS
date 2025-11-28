/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using System;
using System.Collections.Generic;
using System.Linq;
using StorIA.Core.Domain.Attributes;
using StorIA.Core.Domain.Entities.HRM;
using StorIA.Core.Domain.Enums;
using StorIA.Core.Domain.Events;
using StorIA.Core.Domain.Events.HRM;
using StorIA.Core.Domain.Snapshots;

namespace StorIA.Core.Domain.Entities
{
    /// <summary>
    /// Represents a batch processing of employee payments for a specific period.
    /// </summary>
    /// <remarks>
    /// Aggregate Root for payroll processing. Handles calculation and finalization of payslips.
    /// </remarks>
    public class PayrollRun : AggregateRoot
    {
        /// <summary>
        /// Identifier of the tenant.
        /// </summary>
        public Guid TenantId { get; private set; }

        /// <summary>
        /// Start date of the pay period.
        /// </summary>
        public DateTime PayPeriodStartDate { get; private set; }

        /// <summary>
        /// End date of the pay period.
        /// </summary>
        public DateTime PayPeriodEndDate { get; private set; }

        /// <summary>
        /// Scheduled date for fund disbursement.
        /// </summary>
        public DateTime PaymentDate { get; private set; }

        /// <summary>
        /// Current lifecycle status of the run.
        /// </summary>
        public PayrollRunStatus Status { get; private set; }

        /// <summary>
        /// Internal collection of generated payslips.
        /// </summary>
        private readonly List<Payslip> _payslips = new List<Payslip>();

        /// <summary>
        /// Collection of payslips included in this run.
        /// </summary>
        public IReadOnlyCollection<Payslip> Payslips => _payslips.AsReadOnly();

        /// <summary>
        /// Required for ORM.
        /// </summary>
        public PayrollRun() { }

        /// <summary>
        /// Starts a new payroll run draft.
        /// </summary>
        public static PayrollRun Initiate(
            Guid tenantId,
            DateTime payPeriodStartDate,
            DateTime payPeriodEndDate,
            DateTime paymentDate)
        {
            var run = new PayrollRun();
            var id = Guid.NewGuid();
            run.ApplyChange(new PayrollRunInitiated_v1(id, tenantId, payPeriodStartDate, payPeriodEndDate, paymentDate));
            return run;
        }

        /// <summary>
        /// Performs calculation of net pay for all employees.
        /// </summary>
        public void Calculate(List<Payslip> payslips)
        {
            if (Status != PayrollRunStatus.Draft)
                throw new InvalidOperationException("Payroll can only be calculated from Draft state.");

            ApplyChange(new PayrollRunCalculated_v1(Id, payslips));
        }

        /// <summary>
        /// Locks the payroll run and prepares for payment.
        /// </summary>
        public void FinalizeRun()
        {
            if (Status != PayrollRunStatus.Calculated)
                throw new InvalidOperationException("Payroll must be calculated before it can be finalized.");

            // In a real implementation, this would likely raise another event
            // to be handled by a projection that generates journal entries, etc.
            Status = PayrollRunStatus.Finalized;
        }

        /// <inheritdoc />
        protected override void When(IDomainEvent @event)
        {
            switch (@event)
            {
                case PayrollRunInitiated_v1 e:
                    Id = e.AggregateId;
                    TenantId = e.TenantId;
                    PayPeriodStartDate = e.PayPeriodStartDate;
                    PayPeriodEndDate = e.PayPeriodEndDate;
                    PaymentDate = e.PaymentDate;
                    Status = PayrollRunStatus.Draft;
                    break;
                case PayrollRunCalculated_v1 e:
                    _payslips.Clear();
                    _payslips.AddRange(e.Payslips);
                    Status = PayrollRunStatus.Calculated;
                    break;
            }
        }

        /// <inheritdoc />
        public override Snapshot? CreateSnapshot() => null;

        /// <inheritdoc />
        public override void RestoreFromSnapshot(Snapshot? snapshot) { }
    }
}
