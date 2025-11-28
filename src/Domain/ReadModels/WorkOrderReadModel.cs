/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using StorIA.Core.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StorIA.Core.Domain.ReadModels
{
    /// <summary>
    /// A denormalized read model representing a manufacturing work order.
    /// </summary>
    [Table("WorkOrderReadModel")]
    public class WorkOrderReadModel
    {
        /// <summary>
        /// Gets or sets the unique identifier of the work order.
        /// </summary>
        [Key]
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the tenant identifier.
        /// </summary>
        public Guid TenantId { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the finished good to be produced.
        /// </summary>
        public Guid ItemId { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the finished good to be produced.
        /// </summary>
        public Guid FinishedGoodId { get; set; }

        /// <summary>
        /// Gets or sets the name of the finished good.
        /// </summary>
        public string FinishedGoodName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the name of the finished good (Legacy/Alias).
        /// </summary>
        public string ItemName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the work order number.
        /// </summary>
        public string WorkOrderNumber { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the identifier of the Bill of Materials used.
        /// </summary>
        public Guid BOMId { get; set; }

        /// <summary>
        /// Gets or sets the name of the Bill of Materials used.
        /// </summary>
        public string BOMName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the quantity to be produced.
        /// </summary>
        [Column(TypeName = "decimal(18, 5)")]
        public decimal Quantity { get; set; }

        /// <summary>
        /// Gets or sets the quantity to be produced (Alias).
        /// </summary>
        [Column(TypeName = "decimal(18, 5)")]
        public decimal QuantityToProduce { get; set; }

        /// <summary>
        /// Gets or sets the quantity actually produced.
        /// </summary>
        [Column(TypeName = "decimal(18, 5)")]
        public decimal QuantityProduced { get; set; }

        /// <summary>
        /// Gets or sets the planned start date for production.
        /// </summary>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// Gets or sets the planned or actual end date for production.
        /// </summary>
        public DateTime EndDate { get; set; }

        /// <summary>
        /// Gets or sets the due date for production.
        /// </summary>
        public DateTime DueDate { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the associated sales order.
        /// </summary>
        public Guid? SalesOrderId { get; set; }

        /// <summary>
        /// Gets or sets the current status of the work order.
        /// </summary>
        public WorkOrderStatus Status { get; set; }

        /// <summary>
        /// Gets or sets the timestamp when the work order was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Gets or sets the timestamp when the work order was last updated.
        /// </summary>
        public DateTime UpdatedAt { get; set; }

        /// <summary>
        /// Gets or sets the timestamp when the work order was completed.
        /// </summary>
        public DateTime? CompletedAt { get; set; }
    }
}
