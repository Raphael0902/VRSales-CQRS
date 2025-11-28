/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using System;
using MediatR;
using StorIA.Core.Domain.ReadModels;

namespace StorIA.Core.Application.Features.Manufacturing.WorkOrders.Queries
{
    /// <summary>
    /// Represents a query to retrieve the current status and details of a specific work order.
    /// </summary>
    /// <remarks>
    /// This query returns a <see cref="WorkOrderReadModel"/>, which is a denormalized projection
    /// of the work order, suitable for displaying its current state, progress, and related information.
    /// </remarks>
    public class GetWorkOrderStatusQuery : IRequest<WorkOrderReadModel>
    {
        /// <summary>
        /// Gets or sets the unique identifier of the work order to query.
        /// </summary>
        public Guid WorkOrderId { get; set; }
    }
}
