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
using StorIA.Core.Domain.Events.Procurement;
using StorIA.Core.Domain.Snapshots;

namespace StorIA.Core.Domain.Entities
{
    /// <summary>
    /// Represents a formal request to a supplier to purchase goods or services.
    /// </summary>
    /// <remarks>
    /// Aggregate Root for the procurement lifecycle (Draft -> Approved -> Receiving -> Completed).
    /// </remarks>
    public class PurchaseOrder : AggregateRoot
    {
        /// <summary>
        /// Identifier of the tenant context.
        /// </summary>
        public Guid TenantId { get; private set; }

        /// <summary>
        /// Foreign key referencing the vendor.
        /// </summary>
        public Guid SupplierId { get; private set; }

        /// <summary>
        /// Date the order was placed.
        /// </summary>
        public DateTime OrderDate { get; private set; }

        /// <summary>
        /// Current lifecycle status.
        /// </summary>
        public PurchaseOrderStatus Status { get; private set; }

        /// <summary>
        /// Calculated total value of the order.
        /// </summary>
        public decimal TotalAmount => _lineItems.Sum(li => li.TotalPrice);

        /// <summary>
        /// Internal collection of items.
        /// </summary>
        private readonly List<PurchaseOrderLineItem> _lineItems = new List<PurchaseOrderLineItem>();

        /// <summary>
        /// Collection of items to be purchased.
        /// </summary>
        public IReadOnlyCollection<PurchaseOrderLineItem> LineItems => _lineItems.AsReadOnly();

        /// <summary>
        /// Required for ORM.
        /// </summary>
#pragma warning disable CS8618
        public PurchaseOrder() { }
#pragma warning restore CS8618

        /// <summary>
        /// Creates a new draft purchase order.
        /// </summary>
        /// <param name="tenantId">Tenant scope.</param>
        /// <param name="supplierId">Supplier ID.</param>
        /// <param name="lineItems">Initial items.</param>
        /// <returns>New <see cref="PurchaseOrder"/>.</returns>
        public static PurchaseOrder Create(Guid tenantId, Guid supplierId, IEnumerable<PurchaseOrderLineItem> lineItems)
        {
            if (!lineItems.Any())
            {
                throw new InvalidOperationException("A purchase order must have at least one line item.");
            }

            var order = new PurchaseOrder();
            var id = Guid.NewGuid();
            var orderDate = DateTime.UtcNow;

            order.ApplyChange(new PurchaseOrderCreated_v1(id, tenantId, supplierId, orderDate, lineItems.ToList()));

            return order;
        }

        /// <summary>
        /// Approves the order for submission to supplier.
        /// </summary>
        public void Approve()
        {
            if (Status != PurchaseOrderStatus.Draft && Status != PurchaseOrderStatus.PendingApproval)
                throw new InvalidOperationException("Only draft or pending approval orders can be approved.");

            ApplyChange(new PurchaseOrderApproved_v1(Id));
        }

        /// <summary>
        /// Registers receipt of a line item.
        /// </summary>
        public void ReceiveLineItem(Guid purchaseOrderLineItemId, decimal quantityReceived)
        {
            if (Status != PurchaseOrderStatus.Approved && Status != PurchaseOrderStatus.Receiving)
                throw new InvalidOperationException("Only approved or partially received orders can have items received.");

            ApplyChange(new PurchaseOrderLineReceived_v1(Id, purchaseOrderLineItemId, quantityReceived));
        }

        /// <summary>
        /// Cancels the order.
        /// </summary>
        public void Cancel()
        {
            if (Status == PurchaseOrderStatus.Completed || Status == PurchaseOrderStatus.Cancelled)
                throw new InvalidOperationException("Cannot cancel a completed or already cancelled order.");

            ApplyChange(new PurchaseOrderCancelled_v1(Id));
        }

        /// <inheritdoc />
        protected override void When(IDomainEvent @event)
        {
            switch (@event)
            {
                case PurchaseOrderCreated_v1 e:
                    Id = e.AggregateId;
                    TenantId = e.TenantId;
                    SupplierId = e.SupplierId;
                    OrderDate = e.OrderDate;
                    Status = PurchaseOrderStatus.Draft;
                    _lineItems.AddRange(e.LineItems);
                    break;

                case PurchaseOrderApproved_v1:
                    Status = PurchaseOrderStatus.Approved;
                    break;

                case PurchaseOrderLineReceived_v1 e:
                    var lineItem = _lineItems.FirstOrDefault(li => li.Id == e.PurchaseOrderLineItemId);
                    if (lineItem != null)
                    {
                        lineItem.ReceiveQuantity(e.QuantityReceived);
                        Status = PurchaseOrderStatus.Receiving;
                        if (_lineItems.All(li => li.QuantityReceived == li.Quantity))
                        {
                            Status = PurchaseOrderStatus.Completed;
                        }
                    }
                    break;

                case PurchaseOrderCancelled_v1:
                    Status = PurchaseOrderStatus.Cancelled;
                    break;
            }
        }

        /// <inheritdoc />
        public override Snapshot? CreateSnapshot() => null;

        /// <inheritdoc />
        public override void RestoreFromSnapshot(Snapshot? snapshot) { }
    }
}
