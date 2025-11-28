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
    /// Represents a command to create a new manufacturing work order.
    /// </summary>
    /// <remarks>
    /// This command initiates a production run for a specific quantity of a finished good.
    /// It links to a Bill of Materials (BOM) to define the required components and may be
    /// associated with a sales order if it's being produced to fulfill a customer's request.
    /// </remarks>
    public class CreateWorkOrderCommand : IRequest<Guid>
    {
        /// <summary>Gets or sets the ID of the tenant creating the work order.</summary>
        public Guid TenantId { get; set; }

        /// <summary>Gets or sets the unique number or code for the work order.</summary>
        public string WorkOrderNumber { get; set; } = string.Empty;

        /// <summary>Gets or sets the ID of the Bill of Materials (BOM) to be used.</summary>
        public Guid BOMId { get; set; }

        /// <summary>Gets or sets the ID of the finished good to be produced.</summary>
        public Guid FinishedGoodId { get; set; }

        /// <summary>Gets or sets the target quantity of the finished good to produce.</summary>
        public decimal QuantityToProduce { get; set; }

        /// <summary>Gets or sets the date by which the work order should be completed.</summary>
        public DateTime DueDate { get; set; }

        /// <summary>Gets or sets the optional ID of a sales order that this work order is intended to fulfill.</summary>
        public Guid? SalesOrderId { get; set; }
    }
}
