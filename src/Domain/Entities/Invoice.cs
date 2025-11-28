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
using System.Linq;
using StorIA.Core.Domain.Enums;
using StorIA.Core.Domain.Events;
using StorIA.Core.Domain.Events.Financials;
using StorIA.Core.Domain.Snapshots;

namespace StorIA.Core.Domain.Entities
{
    /// <summary>
    /// Represents a commercial invoice issued to a customer.
    /// </summary>
    /// <remarks>
    /// Aggregate Root responsible for the lifecycle of an accounts receivable document.
    /// Manages state transitions (Draft -> Issued -> Paid) and payment validation.
    /// </remarks>
    public class Invoice : AggregateRoot
    {
        /// <summary>
        /// Identifier of the tenant issuing the invoice.
        /// </summary>
        public Guid TenantId { get; private set; }

        /// <summary>
        /// Foreign key referencing the source <see cref="SalesOrder"/>.
        /// </summary>
        public Guid SalesOrderId { get; private set; }

        /// <summary>
        /// Foreign key referencing the <see cref="Customer"/> being billed.
        /// </summary>
        public Guid CustomerId { get; private set; }

        /// <summary>
        /// The date the invoice was finalized and became a legal obligation.
        /// </summary>
        public DateTime IssueDate { get; private set; }

        /// <summary>
        /// The deadline for payment.
        /// </summary>
        public DateTime DueDate { get; private set; }

        /// <summary>
        /// The total monetary value of the invoice.
        /// </summary>
        /// <value>Must be equal to the sum of line items.</value>
        public decimal TotalAmount { get; private set; }

        /// <summary>
        /// The current lifecycle state of the invoice.
        /// </summary>
        public InvoiceStatus Status { get; private set; }

        /// <summary>
        /// Internal collection of invoice line items.
        /// </summary>
        private readonly List<InvoiceLineItem> _lineItems = new List<InvoiceLineItem>();

        /// <summary>
        /// Collection of items billed in this invoice.
        /// </summary>
        public IReadOnlyCollection<InvoiceLineItem> LineItems => _lineItems.AsReadOnly();

        /// <summary>
        /// Private constructor for ORM.
        /// </summary>
#pragma warning disable CS8618
        public Invoice() { }
#pragma warning restore CS8618

        /// <summary>
        /// Creates a new Invoice based on a sales order.
        /// </summary>
        /// <param name="tenantId">The tenant scope.</param>
        /// <param name="salesOrderId">The source sales order.</param>
        /// <param name="customerId">The bill-to customer.</param>
        /// <param name="totalAmount">The total amount.</param>
        /// <param name="lineItems">The breakdown of items.</param>
        /// <param name="paymentTermsDays">Number of days until payment is due (default 30).</param>
        /// <returns>A new <see cref="Invoice"/> aggregate.</returns>
        public static Invoice Create(
            Guid tenantId,
            Guid salesOrderId,
            Guid customerId,
            decimal totalAmount,
            IEnumerable<InvoiceLineItem> lineItems,
            int paymentTermsDays = 30)
        {
            var invoice = new Invoice();
            var id = Guid.NewGuid();
            var issueDate = DateTime.UtcNow;
            var dueDate = issueDate.AddDays(paymentTermsDays);

            invoice.ApplyChange(new InvoiceCreated(id, tenantId, salesOrderId, customerId, issueDate, dueDate, totalAmount, lineItems.ToList()));

            return invoice;
        }

        /// <summary>
        /// Registers a full payment against the invoice.
        /// </summary>
        /// <param name="userId">The user recording the payment.</param>
        /// <param name="amountPaid">The amount received.</param>
        /// <exception cref="InvalidOperationException">Thrown if invoice is not in a payable state or amount is partial.</exception>
        public void Pay(Guid userId, decimal amountPaid)
        {
            if (Status != InvoiceStatus.Issued && Status != InvoiceStatus.Overdue)
            {
                throw new InvalidOperationException("Only an issued or overdue invoice can be paid.");
            }

            if (amountPaid != TotalAmount)
            {
                // Invariant: Only full payments are supported in this version.
                throw new InvalidOperationException("Partial payments are not supported. The amount paid must equal the total amount.");
            }

            ApplyChange(new InvoicePaidEvent(this.Id, this.TenantId, DateTime.UtcNow, amountPaid, userId));
            ApplyChange(new InvoiceStatusChanged(this.Id, InvoiceStatus.Paid));
        }

        /// <inheritdoc />
        protected override void When(IDomainEvent @event)
        {
            switch (@event)
            {
                case InvoiceCreated e:
                    Id = e.AggregateId;
                    TenantId = e.TenantId;
                    SalesOrderId = e.SalesOrderId;
                    CustomerId = e.CustomerId;
                    IssueDate = e.IssueDate;
                    DueDate = e.DueDate;
                    TotalAmount = e.TotalAmount;
                    Status = InvoiceStatus.Issued; // Default status on creation
                    _lineItems.AddRange(e.LineItems);
                    break;

                case InvoiceStatusChanged e:
                    Status = e.NewStatus;
                    break;

                case InvoicePaidEvent:
                    // Logic handled by status change, this event is for auditing/integration.
                    break;
            }
        }

        /// <inheritdoc />
        public override Snapshot? CreateSnapshot() => throw new NotImplementedException();

        /// <inheritdoc />
        public override void RestoreFromSnapshot(Snapshot? snapshot) { }
    }
}
