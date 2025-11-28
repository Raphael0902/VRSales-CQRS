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
using StorIA.Core.Domain.Enums;
using StorIA.Core.Domain.Events;
using StorIA.Core.Domain.Events.Procurement;
using StorIA.Core.Domain.Snapshots;

namespace StorIA.Core.Domain.Entities;

/// <summary>
/// Represents an invoice received from a supplier (Accounts Payable).
/// </summary>
public class SupplierInvoice : AggregateRoot
{
    /// <summary>
    /// Identifier of the tenant responsible for paying this invoice.
    /// </summary>
    public Guid TenantId { get; private set; }

    /// <summary>
    /// Foreign key referencing the <see cref="Supplier"/> who issued the invoice.
    /// </summary>
    public Guid SupplierId { get; private set; }

    /// <summary>
    /// Foreign key referencing the related <see cref="PurchaseOrder"/>.
    /// </summary>
    public Guid PurchaseOrderId { get; private set; }

    /// <summary>
    /// The unique invoice number provided by the supplier.
    /// </summary>
    public string InvoiceNumber { get; private set; } = string.Empty;

    /// <summary>
    /// The date the invoice was issued by the supplier.
    /// </summary>
    public DateTime InvoiceDate { get; private set; }

    /// <summary>
    /// The date payment is due to the supplier.
    /// </summary>
    public DateTime DueDate { get; private set; }

    /// <summary>
    /// The total amount to be paid.
    /// </summary>
    public decimal TotalAmount { get; private set; }

    /// <summary>
    /// The current approval status of the invoice.
    /// </summary>
    public SupplierInvoiceStatus Status { get; private set; }

    /// <summary>
    /// Required for ORM.
    /// </summary>
    public SupplierInvoice() { }

    /// <summary>
    /// Registers a new supplier invoice in the system.
    /// </summary>
    /// <param name="tenantId">The tenant scope.</param>
    /// <param name="supplierId">The supplier ID.</param>
    /// <param name="purchaseOrderId">The PO ID.</param>
    /// <param name="invoiceNumber">The external invoice number.</param>
    /// <param name="invoiceDate">The issue date.</param>
    /// <param name="dueDate">The due date.</param>
    /// <param name="totalAmount">The total amount.</param>
    /// <returns>A new <see cref="SupplierInvoice"/> aggregate.</returns>
    public static SupplierInvoice Create(
        Guid tenantId,
        Guid supplierId,
        Guid purchaseOrderId,
        string invoiceNumber,
        DateTime invoiceDate,
        DateTime dueDate,
        decimal totalAmount)
    {
        if (string.IsNullOrWhiteSpace(invoiceNumber))
            throw new InvalidOperationException("Invoice number cannot be empty.");
        if (totalAmount <= 0)
            throw new InvalidOperationException("Invoice total amount must be positive.");

        var invoice = new SupplierInvoice();
        var id = Guid.NewGuid();

        invoice.ApplyChange(new SupplierInvoiceRegistered_v1(
            id,
            tenantId,
            supplierId,
            purchaseOrderId,
            invoiceNumber,
            invoiceDate,
            dueDate,
            totalAmount
        ));

        return invoice;
    }

    /// <summary>
    /// Approves the invoice for payment.
    /// </summary>
    public void Approve()
    {
        if (Status != SupplierInvoiceStatus.Registered && Status != SupplierInvoiceStatus.PendingApproval)
            throw new InvalidOperationException("Only registered or pending approval invoices can be approved.");

        ApplyChange(new SupplierInvoiceApproved_v1(Id));
    }

    /// <inheritdoc />
    protected override void When(IDomainEvent @event)
    {
        switch (@event)
        {
            case SupplierInvoiceRegistered_v1 e:
                Id = e.AggregateId;
                TenantId = e.TenantId;
                SupplierId = e.SupplierId;
                PurchaseOrderId = e.PurchaseOrderId;
                InvoiceNumber = e.InvoiceNumber;
                InvoiceDate = e.InvoiceDate;
                DueDate = e.DueDate;
                TotalAmount = e.TotalAmount;
                Status = SupplierInvoiceStatus.Registered;
                break;

            case SupplierInvoiceApproved_v1:
                Status = SupplierInvoiceStatus.Approved;
                break;
        }
    }

    /// <inheritdoc />
    public override Snapshot? CreateSnapshot() => null;

    /// <inheritdoc />
    public override void RestoreFromSnapshot(Snapshot? snapshot) { }
}
