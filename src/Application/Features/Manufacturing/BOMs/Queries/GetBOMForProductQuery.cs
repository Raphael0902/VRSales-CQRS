/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using System;
using MediatR;
using StorIA.Core.Domain.ReadModels;

namespace StorIA.Core.Application.Features.Manufacturing.BOMs.Queries
{
    /// <summary>
    /// Represents a query to retrieve the Bill of Materials (BOM) for a specific finished good.
    /// </summary>
    /// <remarks>
    /// This query takes the ID of a manufacturable item (a finished good) and returns its
    /// corresponding BOM, which details the components needed for its production. The result is
    /// a <see cref="BillOfMaterialsReadModel"/>, a denormalized projection suitable for display.
    /// </remarks>
    public class GetBOMForProductQuery : IRequest<BillOfMaterialsReadModel>
    {
        /// <summary>
        /// Gets or sets the unique identifier of the finished good for which to retrieve the BOM.
        /// </summary>
        public Guid FinishedGoodId { get; set; }
    }
}
