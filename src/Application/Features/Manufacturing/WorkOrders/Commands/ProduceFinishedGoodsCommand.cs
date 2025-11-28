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
    /// Represents a command to record the production of finished goods from a work order.
    /// </summary>
    /// <remarks>
    /// This command is used to signal that a certain quantity of the final product has been
    /// successfully manufactured. The handler for this command will increase the stock level
    /// of the finished good and update the status of the work order.
    /// </remarks>
    public class ProduceFinishedGoodsCommand : IRequest
    {
        /// <summary>Gets or sets the ID of the work order that produced the goods.</summary>
        public Guid WorkOrderId { get; set; }

        /// <summary>Gets or sets the quantity of goods that were produced.</summary>
        public decimal QuantityProduced { get; set; }

        /// <summary>Gets or sets the unit of measure for the quantity produced (e.g., "units", "kg").</summary>
        public string UnitOfMeasure { get; set; } = string.Empty;

        /// <summary>Gets or sets the ID of the user reporting the production.</summary>
        public Guid UserId { get; set; }
    }
}
