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

using StorIA.Core.Domain.Enums;

namespace StorIA.Core.Application.DTOs
{
    /// <summary>
    /// Represents a Data Transfer Object for a sales order.
    /// </summary>
    /// <remarks>
    /// This immutable record is the client-facing representation of a sales order. It is often created
    /// from an accepted quote and includes denormalized customer information for efficient display.
    /// </remarks>
    public record SalesOrderDto
    {
        /// <summary>Gets the unique identifier of the sales order.</summary>
        public Guid Id { get; init; }

        /// <summary>Gets the identifier of the tenant that owns this sales order.</summary>
        public Guid TenantId { get; init; }

        /// <summary>Gets the identifier of the customer who placed the order.</summary>
        public Guid CustomerId { get; init; }

        /// <summary>Gets the denormalized name of the customer.</summary>
        public string CustomerName { get; init; } = string.Empty;

        /// <summary>Gets the identifier of the quote from which this order was generated.</summary>
        public Guid QuoteId { get; init; }

        /// <summary>Gets the date the order was placed.</summary>
        public DateTime OrderDate { get; init; }

        /// <summary>Gets the current status of the order (e.g., Pending, Fulfilled, Canceled).</summary>
        public SalesOrderStatus Status { get; init; }

        /// <summary>Gets the total amount of the order.</summary>
        public decimal TotalAmount { get; init; }

        /// <summary>Gets the list of individual line items in the order.</summary>
        public List<SalesOrderLineItemDto> LineItems { get; init; } = new();
    }

    /// <summary>
    /// Represents a single line item within a <see cref="SalesOrderDto"/>.
    /// </summary>
    public record SalesOrderLineItemDto
    {
        /// <summary>Gets the unique identifier of the line item.</summary>
        public Guid Id { get; init; }

        /// <summary>Gets the identifier of the product or service item being ordered.</summary>
        public Guid ItemId { get; init; }

        /// <summary>Gets the description of the line item.</summary>
        public string Description { get; init; } = string.Empty;

        /// <summary>Gets the quantity of the item being ordered.</summary>
        public int Quantity { get; init; }

        /// <summary>Gets the price per unit of the item.</summary>
        public decimal UnitPrice { get; init; }

        /// <summary>Gets the total calculated price for this line item (Quantity * UnitPrice).</summary>
        public decimal TotalPrice { get; init; }
    }
}
