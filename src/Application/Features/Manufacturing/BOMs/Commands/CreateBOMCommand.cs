/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/

using System;
using System.Collections.Generic;
using MediatR;
using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Application.Features.Manufacturing.BOMs.Commands
{
    /// <summary>
    /// Represents a command to create a new Bill of Materials (BOM).
    /// </summary>
    /// <remarks>
    /// A BOM defines the recipe for a manufactured item, specifying the raw materials (components)
    /// required to produce a certain quantity of a finished good. This command encapsulates
    /// all the necessary data to create a new BOM.
    /// </remarks>
    public class CreateBOMCommand : IRequest<Guid>
    {
        /// <summary>Gets or sets the name of the BOM.</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>Gets or sets an optional description for the BOM.</summary>
        public string? Description { get; set; }

        /// <summary>Gets or sets the ID of the finished good (item) that this BOM produces.</summary>
        public Guid FinishedGoodId { get; set; }

        /// <summary>Gets or sets the quantity of the finished good produced by one execution of this BOM.</summary>
        public decimal QuantityProduced { get; set; }

        /// <summary>Gets or sets the list of components (raw materials) and their required quantities.</summary>
        public List<BillOfMaterialsLineItem> Components { get; set; } = new();
    }
}
