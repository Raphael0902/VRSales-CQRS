/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using System;
using MediatR;
using StorIA.Core.Domain.ReadModels;

namespace StorIA.Core.Application.Features.HRM.Employees.Queries
{
    /// <summary>
    /// Represents a query to retrieve the detailed profile of a specific employee.
    /// </summary>
    /// <remarks>
    /// This query takes an employee's ID and returns their complete profile, which is
    /// represented by the <see cref="EmployeeReadModel"/>. This read model is a denormalized
    /// projection suitable for display in a user interface.
    /// </remarks>
    public class GetEmployeeProfileQuery : IRequest<EmployeeReadModel>
    {
        /// <summary>
        /// Gets or sets the unique identifier of the employee whose profile is to be retrieved.
        /// </summary>
        public Guid EmployeeId { get; set; }
    }
}
