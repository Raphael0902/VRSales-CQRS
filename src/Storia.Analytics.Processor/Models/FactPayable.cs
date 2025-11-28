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

namespace Storia.Analytics.Processor.Models;

/// <summary>
/// Represents a fact record in the 'Accounts Payable' analytical domain.
/// Tracks financial liabilities owed to suppliers.
/// </summary>
public class FactPayable
{
    /// <summary>
    /// Gets or sets the unique identifier for the invoice.
    /// Acts as the primary key in the fact table.
    /// </summary>
    public Guid InvoiceId { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the tenant context.
    /// Essential for multi-tenant data isolation and row-level security.
    /// </summary>
    public Guid TenantId { get; set; }

    /// <summary>
    /// Gets or sets the foreign key to the Supplier dimension.
    /// </summary>
    public Guid SupplierId { get; set; }

    /// <summary>
    /// Gets or sets the foreign key to the originating Purchase Order (degenerate dimension).
    /// </summary>
    public Guid PurchaseOrderId { get; set; }

    /// <summary>
    /// Gets or sets the date the invoice was issued.
    /// </summary>
    public DateTime InvoiceDate { get; set; }

    /// <summary>
    /// Gets or sets the payment due date.
    /// Used for aging analysis and cash flow forecasting.
    /// </summary>
    public DateTime DueDate { get; set; }

    /// <summary>
    /// Gets or sets the total monetary amount to be paid.
    /// </summary>
    public decimal TotalAmount { get; set; }
}
