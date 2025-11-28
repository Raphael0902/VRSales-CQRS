/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 * Original File Author: Pedro Henrique (phkaiser13)
 *
 * License:
 *   Licensed under the Apache License, Version 2.0 (the "License");
 *   you may not use this file except in compliance with the License.
 *   You may obtain a copy of the License at:
 *       http://www.apache.org/licenses/LICENSE-2.0
 *   This software is distributed on an "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS
 *   OF ANY KIND, either express or implied. See the License for the specific language
 *   governing permissions and limitations under the License.
 *
 * Distribution & Contribution:
 *   This project is open-source and contributions are welcome. Please visit
 *   https://github.com/phkaiser13/Storia-LITE for documentation, issue tracking, and contribution guidelines.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using System;

namespace StorIA.Core.Domain.Entities
{
    /// <summary>
    /// Represents a single line item in a purchase order.
    /// </summary>
    public class PurchaseOrderLineItem : BaseEntity
    {
        /// <summary>
        /// Foreign key referencing the item to be purchased.
        /// </summary>
        public Guid ItemId { get; private set; }

        /// <summary>
        /// Item description.
        /// </summary>
        public string Description { get; private set; }

        /// <summary>
        /// Quantity ordered.
        /// </summary>
        public decimal Quantity { get; private set; }

        /// <summary>
        /// Price per unit.
        /// </summary>
        public decimal UnitPrice { get; private set; }

        /// <summary>
        /// Total cost for this line.
        /// </summary>
        public decimal TotalPrice => Quantity * UnitPrice;

        /// <summary>
        /// Quantity of goods received against this line item.
        /// </summary>
        /// <remarks>
        /// Tracks partial delivery.
        /// </remarks>
        public decimal QuantityReceived { get; private set; }

        /// <summary>
        /// Private constructor for ORM.
        /// </summary>
        private PurchaseOrderLineItem()
        {
            Description = string.Empty;
        }

        /// <summary>
        /// Creates a new line item.
        /// </summary>
        public PurchaseOrderLineItem(Guid itemId, string description, decimal quantity, decimal unitPrice)
        {
            if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be positive.");
            if (unitPrice < 0) throw new ArgumentOutOfRangeException(nameof(unitPrice), "Unit price cannot be negative.");

            Id = Guid.NewGuid();
            ItemId = itemId;
            Description = description;
            Quantity = quantity;
            UnitPrice = unitPrice;
            QuantityReceived = 0;
        }

        /// <summary>
        /// Increments the received quantity.
        /// </summary>
        /// <param name="quantity">Amount received.</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if quantity is not positive.</exception>
        /// <exception cref="InvalidOperationException">Thrown if total received exceeds ordered quantity.</exception>
        public void ReceiveQuantity(decimal quantity)
        {
            if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity), "Received quantity must be positive.");
            if (QuantityReceived + quantity > Quantity) throw new InvalidOperationException("Cannot receive more than the ordered quantity.");
            QuantityReceived += quantity;
        }
    }
}
