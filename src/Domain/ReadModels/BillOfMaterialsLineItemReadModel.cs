/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StorIA.Core.Domain.ReadModels
{
    /// <summary>
    /// A denormalized read model representing a component in a Bill of Materials.
    /// </summary>
    [Table("BillOfMaterialsLineItemReadModel")]
    public class BillOfMaterialsLineItemReadModel
    {
        /// <summary>
        /// Gets or sets the unique identifier of the line item.
        /// </summary>
        [Key]
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the parent Bill of Materials read model.
        /// </summary>
        public Guid BillOfMaterialsReadModelId { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the component item.
        /// </summary>
        public Guid ItemId { get; set; }

        /// <summary>
        /// Gets or sets the name of the component item.
        /// </summary>
        /// <remarks>
        /// Denormalized to avoid joins.
        /// </remarks>
        public string ItemName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the quantity required per unit of the parent item.
        /// </summary>
        [Column(TypeName = "decimal(18, 5)")]
        public decimal Quantity { get; set; }

        /// <summary>
        /// Gets or sets the unit of measure for the quantity.
        /// </summary>
        public string UnitOfMeasure { get; set; } = string.Empty;
    }
}
