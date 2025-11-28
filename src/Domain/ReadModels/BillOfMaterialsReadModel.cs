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
    /// A denormalized read model representing a Bill of Materials (BOM).
    /// </summary>
    [Table("BillOfMaterialsReadModel")]
    public class BillOfMaterialsReadModel
    {
        /// <summary>
        /// Gets or sets the unique identifier of the BOM.
        /// </summary>
        [Key]
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the tenant identifier.
        /// </summary>
        public Guid TenantId { get; set; }

        /// <summary>
        /// Gets or sets the name of the BOM.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the description of the BOM.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the finished good this BOM produces.
        /// </summary>
        public Guid FinishedGoodId { get; set; }

        /// <summary>
        /// Gets or sets the name of the finished good.
        /// </summary>
        /// <remarks>Denormalized for efficient display.</remarks>
        public string FinishedGoodName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the quantity of the finished good produced by this BOM.
        /// </summary>
        [Column(TypeName = "decimal(18, 5)")]
        public decimal QuantityProduced { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this BOM is active.
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets or sets the version number of the BOM.
        /// </summary>
        public int BOMVersion { get; set; }

        /// <summary>
        /// Gets or sets the timestamp when the BOM was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Gets or sets the timestamp when the BOM was last updated.
        /// </summary>
        public DateTime UpdatedAt { get; set; }

        /// <summary>
        /// Gets or sets the list of components required by this BOM.
        /// </summary>
        public List<BillOfMaterialsLineItemReadModel> Components { get; set; } = new();
    }
}
