/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using System;
using MediatR;
using StorIA.Core.Domain.ReadModels;

namespace StorIA.Core.Application.Features.HRM.Payroll.Queries
{
    /// <summary>
    /// Represents a query to retrieve the details of a specific payroll run.
    /// </summary>
    /// <remarks>
    /// This query is used to fetch the complete, denormalized record of a payroll run,
    /// as represented by the <see cref="PayrollRunReadModel"/>. This includes the pay period,
    /// payment date, and a list of all payslips generated.
    /// </remarks>
    public class GetPayrollRunQuery : IRequest<PayrollRunReadModel>
    {
        /// <summary>
        /// Gets or sets the unique identifier of the payroll run to be retrieved.
        /// </summary>
        public Guid PayrollRunId { get; set; }
    }
}
