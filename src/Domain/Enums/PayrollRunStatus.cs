/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/

namespace StorIA.Core.Domain.Enums
{
    /// <summary>
    /// Represents the lifecycle states of a <see cref="StorIA.Core.Domain.Entities.PayrollRun"/>.
    /// </summary>
    public enum PayrollRunStatus
    {
        /// <summary>
        /// The payroll run is being set up and has not yet been calculated.
        /// </summary>
        Draft,

        /// <summary>
        /// Payroll values have been calculated but not yet finalized.
        /// Adjustments are still possible.
        /// </summary>
        Calculated,

        /// <summary>
        /// The payroll run is locked and ready for payment processing.
        /// No further changes are allowed.
        /// </summary>
        Finalized,

        /// <summary>
        /// Payments have been disbursed to employees.
        /// </summary>
        Paid,

        /// <summary>
        /// The payroll run has been voided.
        /// </summary>
        Cancelled
    }
}
