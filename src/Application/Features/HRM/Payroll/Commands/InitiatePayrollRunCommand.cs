/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using System;
using MediatR;

namespace StorIA.Core.Application.Features.HRM.Payroll.Commands
{
    /// <summary>
    /// Represents a command to initiate a new payroll processing run for a specific pay period.
    /// </summary>
    /// <remarks>
    /// This command triggers the complex business process of calculating and processing payroll.
    /// The handler will be responsible for fetching all active employees, calculating their earnings,
    /// deductions, and taxes for the given period, and preparing the payroll for payment.
    /// It returns a unique identifier for the payroll run for tracking purposes.
    /// </remarks>
    public class InitiatePayrollRunCommand : IRequest<Guid>
    {
        /// <summary>Gets or sets the start date of the pay period (inclusive).</summary>
        public DateTime PayPeriodStartDate { get; set; }

        /// <summary>Gets or sets the end date of the pay period (inclusive).</summary>
        public DateTime PayPeriodEndDate { get; set; }

        /// <summary>Gets or sets the date on which the payments should be made.</summary>
        public DateTime PaymentDate { get; set; }
    }
}
