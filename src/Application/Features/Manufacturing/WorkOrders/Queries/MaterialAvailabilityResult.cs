/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/

using System;
using System.Collections.Generic;

namespace StorIA.Core.Application.Features.Manufacturing.WorkOrders.Queries
{
    /// <summary>
    /// Represents the result of a <see cref="GetMaterialAvailabilityQuery"/>.
    /// </summary>
    /// <remarks>
    /// This DTO provides a detailed breakdown of material availability for a planned production run.
    /// It includes a simple flag indicating if the production can proceed, and lists of required
    /// and missing materials for detailed analysis.
    /// </remarks>
    public class MaterialAvailabilityResult
    {
        /// <summary>Gets or sets a value indicating whether all required materials are available in sufficient quantities.</summary>
        public bool CanProceed { get; set; }

        /// <summary>Gets or sets a list of all materials required for the production run.</summary>
        public List<MaterialLine> RequiredMaterials { get; set; } = new();

        /// <summary>Gets or sets a list of materials that are not available in the required quantities.</summary>
        public List<MaterialLine> MissingMaterials { get; set; } = new();

        /// <summary>
        /// Represents a single line item in the material availability check.
        /// </summary>
        public class MaterialLine
        {
            /// <summary>Gets or sets the ID of the material (component item).</summary>
            public Guid ItemId { get; set; }

            /// <summary>Gets or sets the name of the material.</summary>
            public string ItemName { get; set; } = string.Empty;

            /// <summary>Gets or sets the total quantity of this material required for the production run.</summary>
            public decimal RequiredQuantity { get; set; }

            /// <summary>Gets or sets the quantity of this material currently available in stock.</summary>
            public decimal AvailableQuantity { get; set; }

            /// <summary>Gets the balance of the material (Available - Required). A negative value indicates a shortfall.</summary>
            public decimal Balance => AvailableQuantity - RequiredQuantity;
        }
    }
}
