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

namespace StorIA.Core.Application.DTOs;

/// <summary>
/// Represents a Data Transfer Object for a purchase order.
/// </summary>
/// <remarks>
/// This DTO is used to transfer data about a purchase order made to a supplier. It serves as a
/// client-friendly representation of the purchase order aggregate root.
/// </remarks>
public class PurchaseOrderDto
{
    /// <summary>Gets or sets the unique identifier of the purchase order.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the identifier of the tenant that owns this purchase order.</summary>
    public Guid TenantId { get; set; }

    /// <summary>Gets or sets the identifier of the supplier for this order.</summary>
    public Guid SupplierId { get; set; }

    /// <summary>Gets or sets the date the purchase order was created.</summary>
    public DateTime OrderDate { get; set; }

    /// <summary>Gets or sets the current status of the purchase order (e.g., Pending, Approved, Received).</summary>
    public PurchaseOrderStatus Status { get; set; }

    /// <summary>Gets or sets the total monetary value of the purchase order.</summary>
    public decimal TotalAmount { get; set; }

    /// <summary>Gets or sets the collection of line items included in the purchase order.</summary>
    public ICollection<PurchaseOrderLineItemDto> LineItems { get; set; } = new List<PurchaseOrderLineItemDto>();
}

/// <summary>
/// Represents a single line item within a <see cref="PurchaseOrderDto"/>.
/// </summary>
public class PurchaseOrderLineItemDto
{
    /// <summary>Gets or sets the unique identifier of the line item.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the identifier of the inventory item being ordered.</summary>
    public Guid ItemId { get; set; }

    /// <summary>Gets or sets the description of the item.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the quantity of the item being ordered.</summary>
    public decimal Quantity { get; set; }

    /// <summary>Gets or sets the price per unit of the item.</summary>
    public decimal UnitPrice { get; set; }

    /// <summary>Gets or sets the total price for this line item (Quantity * UnitPrice).</summary>
    public decimal TotalPrice { get; set; }

    /// <summary>Gets or sets the quantity of this item that has been received so far.</summary>
    public decimal QuantityReceived { get; set; }
}
