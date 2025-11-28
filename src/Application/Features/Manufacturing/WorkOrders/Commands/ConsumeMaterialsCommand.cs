/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/

using System;
using System.Collections.Generic;
using MediatR;
using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Application.Features.Manufacturing.WorkOrders.Commands
{
    /// <summary>
    /// Represents a command to record the consumption of raw materials for a work order.
    /// </summary>
    /// <remarks>
    /// This command is used during the manufacturing process to officially record that
    /// specific materials have been used. This is distinct from allocation; consumption
    /// signifies that the materials are now part of the work-in-progress and can no longer
    /// be returned to general stock.
    /// </remarks>
    public class ConsumeMaterialsCommand : IRequest
    {
        /// <summary>Gets or sets the ID of the work order consuming the materials.</summary>
        public Guid WorkOrderId { get; set; }

        /// <summary>Gets or sets the list of materials and the quantities consumed.</summary>
        public List<ConsumedMaterial> Materials { get; set; } = new();

        /// <summary>Gets or sets the ID of the user reporting the consumption.</summary>
        public Guid UserId { get; set; }
    }
}
