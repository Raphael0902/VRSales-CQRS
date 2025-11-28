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
using StorIA.Core.Domain.Enums;
using System.Collections.Generic;

namespace StorIA.Core.Domain.ReadModels;

/// <summary>
/// A denormalized read model representing a purchase order.
/// </summary>
public class PurchaseOrderReadModel
{
    /// <summary>
    /// Gets or sets the unique identifier of the purchase order.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the tenant identifier.
    /// </summary>
    public Guid TenantId { get; set; }

    /// <summary>
    /// Gets or sets the UTC date and time when the order was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Gets or sets the UTC date and time when the order was last updated.
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the supplier.
    /// </summary>
    public Guid SupplierId { get; set; }

    /// <summary>
    /// Gets or sets the name of the supplier.
    /// </summary>
    /// <remarks>Denormalized to avoid joins.</remarks>
    public string SupplierName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the date the order was placed.
    /// </summary>
    public DateTime OrderDate { get; set; }

    /// <summary>
    /// Gets or sets the current status of the order.
    /// </summary>
    public PurchaseOrderStatus Status { get; set; }

    /// <summary>
    /// Gets or sets the total monetary value of the order.
    /// </summary>
    public decimal TotalAmount { get; set; }

    /// <summary>
    /// Gets or sets the list of items included in this order.
    /// </summary>
    public List<PurchaseOrderLineItemReadModel> LineItems { get; set; } = new();
}
