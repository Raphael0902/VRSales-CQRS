/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using System;
using MediatR;

namespace StorIA.Core.Application.Features.Manufacturing.WorkOrders.Queries
{
    /// <summary>
    /// Represents a query to check the availability of raw materials required for a specific production quantity.
    /// </summary>
    /// <remarks>
    /// This query is used to forecast material needs before creating a work order. It takes a
    /// Bill of Materials (BOM) and a target production quantity, and the handler calculates
    /// whether sufficient quantities of all required components are available in inventory.
    /// The result is a <see cref="MaterialAvailabilityResult"/> detailing the availability of each component.
    /// </remarks>
    public class GetMaterialAvailabilityQuery : IRequest<MaterialAvailabilityResult>
    {
        /// <summary>Gets or sets the ID of the Bill of Materials to check against.</summary>
        public Guid BOMId { get; set; }

        /// <summary>Gets or sets the target quantity of the finished good to produce.</summary>
        public decimal QuantityToProduce { get; set; }
    }
}
