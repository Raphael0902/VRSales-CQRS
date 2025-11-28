/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using System;
using MediatR;

namespace StorIA.Core.Application.Features.Manufacturing.WorkOrders.Commands
{
    /// <summary>
    /// Represents a command to allocate the necessary raw materials to a specific work order.
    /// </summary>
    /// <remarks>
    /// This command triggers the process of reserving the component items listed in a work order's
    /// Bill of Materials (BOM) from the general inventory. The handler will check for sufficient
    /// stock and, if available, decrease the stock levels of the components, effectively moving
    /// them into a "Work in Progress" state for this specific work order.
    /// </remarks>
    public class AllocateMaterialsToWorkOrderCommand : IRequest
    {
        /// <summary>
        /// Gets or sets the unique identifier of the work order to which materials should be allocated.
        /// </summary>
        public Guid WorkOrderId { get; set; }
    }
}
