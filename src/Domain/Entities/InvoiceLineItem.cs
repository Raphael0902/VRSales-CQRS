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
    /// Represents a single billable item within an <see cref="Invoice"/>.
    /// </summary>
    public class InvoiceLineItem : BaseEntity
    {
        /// <summary>
        /// Foreign key referencing the product or service being billed.
        /// </summary>
        public Guid ItemId { get; private set; }

        /// <summary>
        /// A description of the item at the time of invoicing.
        /// </summary>
        /// <remarks>
        /// Copied from the source to ensure historical accuracy even if the product description changes later.
        /// </remarks>
        public string Description { get; private set; }

        /// <summary>
        /// The quantity of units billed.
        /// </summary>
        /// <value>Must be a positive integer.</value>
        public int Quantity { get; private set; }

        /// <summary>
        /// The price per unit at the time of invoicing.
        /// </summary>
        public decimal UnitPrice { get; private set; }

        /// <summary>
        /// Calculated total for this line item (Quantity * UnitPrice).
        /// </summary>
        public decimal TotalPrice => Quantity * UnitPrice;

        /// <summary>
        /// Private constructor for ORM.
        /// </summary>
        private InvoiceLineItem()
        {
            Description = string.Empty;
        }

        /// <summary>
        /// Creates a new invoice line item.
        /// </summary>
        /// <param name="itemId">The product ID.</param>
        /// <param name="description">The item description.</param>
        /// <param name="quantity">The quantity (must be > 0).</param>
        /// <param name="unitPrice">The unit price (must be >= 0).</param>
        public InvoiceLineItem(Guid itemId, string description, int quantity, decimal unitPrice)
        {
            if (quantity <= 0)
            {
                throw new ArgumentException("Quantity must be positive.", nameof(quantity));
            }
            if (unitPrice < 0)
            {
                throw new ArgumentException("Unit price cannot be negative.", nameof(unitPrice));
            }

            Id = Guid.NewGuid();
            ItemId = itemId;
            Description = description;
            Quantity = quantity;
            UnitPrice = unitPrice;
        }
    }
}
