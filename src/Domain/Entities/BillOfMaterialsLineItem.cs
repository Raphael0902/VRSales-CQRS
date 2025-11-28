/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using System;

namespace StorIA.Core.Domain.Entities
{
    /// <summary>
    /// Represents a component line item within a Bill of Materials.
    /// </summary>
    public class BillOfMaterialsLineItem : BaseEntity
    {
        /// <summary>
        /// Foreign key referencing the raw material item.
        /// </summary>
        public Guid ItemId { get; private set; }

        /// <summary>
        /// Quantity required.
        /// </summary>
        public decimal Quantity { get; private set; }

        /// <summary>
        /// Unit of measure code.
        /// </summary>
        public string UnitOfMeasure { get; private set; }

        /// <summary>
        /// Private constructor for ORM.
        /// </summary>
        private BillOfMaterialsLineItem()
        {
            UnitOfMeasure = string.Empty;
        }

        /// <summary>
        /// Creates a new BOM line item.
        /// </summary>
        public BillOfMaterialsLineItem(Guid itemId, decimal quantity, string unitOfMeasure)
        {
            if (quantity <= 0)
                throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be positive.");

            Id = Guid.NewGuid();
            ItemId = itemId;
            Quantity = quantity;
            UnitOfMeasure = unitOfMeasure ?? throw new ArgumentNullException(nameof(unitOfMeasure));
        }
    }
}
