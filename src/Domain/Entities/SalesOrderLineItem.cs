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
    /// Represents a single line item in a sales order.
    /// </summary>
    public class SalesOrderLineItem : BaseEntity
    {
        /// <summary>
        /// Foreign key referencing the product.
        /// </summary>
        public Guid ItemId { get; private set; }

        /// <summary>
        /// Description of the product.
        /// </summary>
        public string Description { get; private set; }

        /// <summary>
        /// Quantity ordered.
        /// </summary>
        public int Quantity { get; private set; }

        /// <summary>
        /// Unit price.
        /// </summary>
        public decimal UnitPrice { get; private set; }

        /// <summary>
        /// Total line price.
        /// </summary>
        public decimal TotalPrice => Quantity * UnitPrice;

        /// <summary>
        /// Private constructor for ORM.
        /// </summary>
        private SalesOrderLineItem()
        {
            Description = string.Empty;
        }

        /// <summary>
        /// Creates a new sales order line item.
        /// </summary>
        public SalesOrderLineItem(Guid itemId, string description, int quantity, decimal unitPrice)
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
