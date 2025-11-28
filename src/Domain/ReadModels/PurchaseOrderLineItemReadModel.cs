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

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StorIA.Core.Domain.ReadModels;

/// <summary>
/// A denormalized read model representing a line item in a purchase order.
/// </summary>
[Table("PurchaseOrderLineItemReadModel")]
public class PurchaseOrderLineItemReadModel
{
    /// <summary>
    /// Gets or sets the unique identifier of the line item.
    /// </summary>
    [Key]
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the parent purchase order.
    /// </summary>
    public Guid PurchaseOrderId { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the item being purchased.
    /// </summary>
    public Guid ItemId { get; set; }

    /// <summary>
    /// Gets or sets the description of the item.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the quantity ordered.
    /// </summary>
    public decimal Quantity { get; set; }

    /// <summary>
    /// Gets or sets the unit price of the item.
    /// </summary>
    public decimal UnitPrice { get; set; }

    /// <summary>
    /// Gets or sets the total price for this line item.
    /// </summary>
    public decimal TotalPrice { get; set; }

    /// <summary>
    /// Gets or sets the quantity received.
    /// </summary>
    public decimal QuantityReceived { get; set; }

    /// <summary>
    /// Gets or sets the parent purchase order read model.
    /// </summary>
    public PurchaseOrderReadModel PurchaseOrder { get; set; } = null!;

    public PurchaseOrderLineItemReadModel() { }

    public PurchaseOrderLineItemReadModel(Guid id)
    {
        Id = id;
    }
}
