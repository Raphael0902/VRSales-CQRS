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
using StorIA.Core.Domain.Attributes;
using StorIA.Core.Domain.Events;

namespace StorIA.Core.Domain.Events.Procurement;

/// <summary>
/// Represents the event when a supplier's invoice is registered in the system.
/// </summary>
/// <param name="AggregateId">The ID of the SupplierInvoice aggregate.</param>
/// <param name="TenantId">The tenant identifier.</param>
/// <param name="SupplierId">The ID of the supplier who issued the invoice.</param>
/// <param name="PurchaseOrderId">The related purchase order ID.</param>
/// <param name="InvoiceNumber">The supplier's unique invoice number.</param>
/// <param name="InvoiceDate">The date on the invoice.</param>
/// <param name="DueDate">The date the invoice payment is due.</param>
/// <param name="TotalAmount">The total amount of the invoice.</param>
[EventVersion(1)]
public record SupplierInvoiceRegistered_v1(
    Guid AggregateId,
    Guid TenantId,
    Guid SupplierId,
    Guid PurchaseOrderId,
    string InvoiceNumber,
    DateTime InvoiceDate,
    DateTime DueDate,
    decimal TotalAmount
) : IDomainEvent
{
    public Guid EventId { get; init; } = Guid.NewGuid();
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
}
