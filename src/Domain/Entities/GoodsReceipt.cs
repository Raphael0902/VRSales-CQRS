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
using StorIA.Core.Domain.Events;
using StorIA.Core.Domain.Events.Procurement;
using StorIA.Core.Domain.Snapshots;

namespace StorIA.Core.Domain.Entities;

/// <summary>
/// Represents the physical receipt of goods against a purchase order.
/// </summary>
/// <remarks>
/// Aggregate Root for inventory inbound logistics.
/// </remarks>
public class GoodsReceipt : AggregateRoot
{
    /// <summary>
    /// Identifier of the tenant.
    /// </summary>
    public Guid TenantId { get; private set; }

    /// <summary>
    /// Foreign key referencing the purchase order.
    /// </summary>
    public Guid PurchaseOrderId { get; private set; }

    /// <summary>
    /// Foreign key referencing the specific PO line item.
    /// </summary>
    public Guid PurchaseOrderLineItemId { get; private set; }

    /// <summary>
    /// The quantity actually received.
    /// </summary>
    public decimal QuantityReceived { get; private set; }

    /// <summary>
    /// Date and time of receipt.
    /// </summary>
    public DateTime ReceivedDate { get; private set; }

    /// <summary>
    /// Foreign key referencing the user who processed the receipt.
    /// </summary>
    public Guid ReceivedBy { get; private set; }

    /// <summary>
    /// Optional lot/batch number for traceability.
    /// </summary>
    public string? LotNumber { get; private set; }

    /// <summary>
    /// Storage location where goods were placed.
    /// </summary>
    public string? Location { get; private set; }

    /// <summary>
    /// Required for ORM.
    /// </summary>
    public GoodsReceipt() { }

    /// <summary>
    /// Creates a new goods receipt record.
    /// </summary>
    /// <param name="tenantId">Tenant scope.</param>
    /// <param name="purchaseOrderId">PO ID.</param>
    /// <param name="purchaseOrderLineItemId">PO Line Item ID.</param>
    /// <param name="quantityReceived">Quantity.</param>
    /// <param name="receivedBy">Receiver User ID.</param>
    /// <param name="lotNumber">Lot number.</param>
    /// <param name="location">Warehouse location.</param>
    /// <returns>New <see cref="GoodsReceipt"/>.</returns>
    public static GoodsReceipt Create(
        Guid tenantId,
        Guid purchaseOrderId,
        Guid purchaseOrderLineItemId,
        decimal quantityReceived,
        Guid receivedBy,
        string? lotNumber,
        string? location)
    {
        if (quantityReceived <= 0)
            throw new InvalidOperationException("Quantity received must be positive.");

        var receipt = new GoodsReceipt();
        var id = Guid.NewGuid();

        receipt.ApplyChange(new GoodsReceived_v1(
            id,
            tenantId,
            purchaseOrderId,
            purchaseOrderLineItemId,
            quantityReceived,
            DateTime.UtcNow,
            receivedBy,
            lotNumber,
            location
        ));

        return receipt;
    }

    /// <inheritdoc />
    protected override void When(IDomainEvent @event)
    {
        switch (@event)
        {
            case GoodsReceived_v1 e:
                Id = e.AggregateId;
                TenantId = e.TenantId;
                PurchaseOrderId = e.PurchaseOrderId;
                PurchaseOrderLineItemId = e.PurchaseOrderLineItemId;
                QuantityReceived = e.QuantityReceived;
                ReceivedDate = e.ReceivedDate;
                ReceivedBy = e.ReceivedBy;
                LotNumber = e.LotNumber;
                Location = e.Location;
                break;
        }
    }

    /// <inheritdoc />
    public override Snapshot? CreateSnapshot() => null;

    /// <inheritdoc />
    public override void RestoreFromSnapshot(Snapshot? snapshot) { }
}
