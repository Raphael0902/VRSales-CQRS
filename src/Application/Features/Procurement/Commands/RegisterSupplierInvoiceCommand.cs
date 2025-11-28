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
using MediatR;

namespace StorIA.Core.Application.Features.Procurement.Commands;

/// <summary>
/// Represents a command to register a newly received supplier invoice in the system.
/// </summary>
/// <param name="SupplierId">The ID of the supplier who sent the invoice.</param>
/// <param name="PurchaseOrderId">The ID of the purchase order to which this invoice relates.</param>
/// <param name="InvoiceNumber">The unique invoice number provided by the supplier.</param>
/// <param name="InvoiceDate">The date the invoice was issued.</param>
/// <param name="DueDate">The date the invoice payment is due.</param>
/// <param name="TotalAmount">The total monetary amount of the invoice.</param>
/// <remarks>
/// This command begins the accounts payable process for a specific purchase. The handler will create
/// a new supplier invoice record, link it to the purchase order, and set its initial status (e.g., "Pending Approval").
/// </remarks>
public record RegisterSupplierInvoiceCommand(
    Guid SupplierId,
    Guid PurchaseOrderId,
    string InvoiceNumber,
    DateTime InvoiceDate,
    DateTime DueDate,
    decimal TotalAmount
) : IRequest<Guid>;
