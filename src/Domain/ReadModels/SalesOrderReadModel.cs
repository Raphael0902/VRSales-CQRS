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
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using StorIA.Core.Domain.Enums;

namespace StorIA.Core.Domain.ReadModels
{
    /// <summary>
    /// A denormalized read model representing a sales order.
    /// </summary>
    [Table("SalesOrderReadModel")]
    public class SalesOrderReadModel
    {
        /// <summary>
        /// Gets or sets the unique identifier of the sales order.
        /// </summary>
        [Key]
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the tenant identifier.
        /// </summary>
        public Guid TenantId { get; set; }

        /// <summary>
        /// Gets or sets the customer identifier.
        /// </summary>
        public Guid CustomerId { get; set; }

        /// <summary>
        /// Gets or sets the quote identifier.
        /// </summary>
        public Guid QuoteId { get; set; }

        /// <summary>
        /// Gets or sets the customer name.
        /// </summary>
        /// <remarks>Denormalized for efficient display.</remarks>
        public string CustomerName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the date the order was placed.
        /// </summary>
        public DateTime OrderDate { get; set; }

        /// <summary>
        /// Gets or sets the current status of the order.
        /// </summary>
        public SalesOrderStatus Status { get; set; }

        /// <summary>
        /// Gets or sets the total monetary value of the order.
        /// </summary>
        [Column(TypeName = "decimal(18, 2)")]
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// Gets or sets the list of items included in this order.
        /// </summary>
        public List<SalesOrderLineItemReadModel> LineItems { get; set; } = new();

        // Flattened Shipping Address
        public string ShippingAddress_Street { get; set; } = string.Empty;
        public string ShippingAddress_City { get; set; } = string.Empty;
        public string ShippingAddress_State { get; set; } = string.Empty;
        public string ShippingAddress_PostalCode { get; set; } = string.Empty;

        // Flattened Billing Address
        public string BillingAddress_Street { get; set; } = string.Empty;
        public string BillingAddress_City { get; set; } = string.Empty;
        public string BillingAddress_State { get; set; } = string.Empty;
        public string BillingAddress_PostalCode { get; set; } = string.Empty;
    }
}
