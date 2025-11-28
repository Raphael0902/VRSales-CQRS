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
using StorIA.Core.Domain.Events.Sales;
using StorIA.Core.Domain.Snapshots;

namespace StorIA.Core.Domain.Entities
{
    /// <summary>
    /// Represents a confirmed order from a customer.
    /// </summary>
    /// <remarks>
    /// Aggregate Root handling the sales fulfillment process.
    /// </remarks>
    public class SalesOrder : AggregateRoot
    {
        /// <summary>
        /// Identifier of the tenant.
        /// </summary>
        public Guid TenantId { get; private set; }

        /// <summary>
        /// Foreign key referencing the buying customer.
        /// </summary>
        public Guid CustomerId { get; private set; }

        /// <summary>
        /// Foreign key referencing the source quote, if any.
        /// </summary>
        public Guid QuoteId { get; private set; }

        /// <summary>
        /// Date the order was confirmed.
        /// </summary>
        public DateTime OrderDate { get; private set; }

        /// <summary>
        /// Shipping address for this order.
        /// </summary>
        public Address ShippingAddress { get; private set; } = null!;

        /// <summary>
        /// Billing address for this order.
        /// </summary>
        public Address BillingAddress { get; private set; } = null!;

        /// <summary>
        /// Current status of the order.
        /// </summary>
        public SalesOrderStatus Status { get; private set; }

        /// <summary>
        /// The discount code applied to the order.
        /// </summary>
        public string DiscountCode { get; private set; } = string.Empty;

        /// <summary>
        /// Total value of all line items.
        /// </summary>
        public decimal TotalAmount => _lineItems.Sum(li => li.TotalPrice);

        /// <summary>
        /// Internal item collection.
        /// </summary>
        private readonly List<SalesOrderLineItem> _lineItems = new List<SalesOrderLineItem>();

        /// <summary>
        /// Items included in this order.
        /// </summary>
        public IReadOnlyCollection<SalesOrderLineItem> LineItems => _lineItems.AsReadOnly();

        /// <summary>
        /// Required for ORM.
        /// </summary>
#pragma warning disable CS8618
        public SalesOrder() { }
#pragma warning restore CS8618

        /// <summary>
        /// Creates a new sales order.
        /// </summary>
        public static SalesOrder Create(
            Guid tenantId,
            Guid customerId,
            Guid quoteId,
            DateTime orderDate,
            Address shippingAddress,
            Address billingAddress,
            IEnumerable<SalesOrderLineItem> lineItems,
            string discountCode = "")
        {
            if (!lineItems.Any())
                throw new InvalidOperationException("Order must have at least one item.");

            var order = new SalesOrder();
            var id = Guid.NewGuid();

            order.ApplyChange(new SalesOrderCreated_v2(
                id,
                tenantId,
                customerId,
                quoteId,
                orderDate,
                shippingAddress,
                billingAddress,
                lineItems.ToList(),
                discountCode));

            return order;
        }

        /// <summary>
        /// Marks the order as billed.
        /// </summary>
        public void Bill(Guid userId)
        {
            if (Status == SalesOrderStatus.Cancelled || Status == SalesOrderStatus.Completed || Status == SalesOrderStatus.Billed)
            {
                throw new InvalidOperationException($"Cannot bill order in status {Status}.");
            }

            var billedItems = _lineItems.Select(li => new SalesOrderBilledEvent.BilledLineItem(
                li.ItemId, li.Description, li.Quantity, li.UnitPrice)).ToList();

            ApplyChange(new SalesOrderBilledEvent(
                Id,
                TenantId,
                CustomerId,
                userId,
                TotalAmount,
                billedItems,
                Guid.NewGuid()
            ));
        }

        /// <summary>
        /// Marks the order as shipped.
        /// </summary>
        public void Ship()
        {
            ApplyChange(new SalesOrderStatusChanged(Id, SalesOrderStatus.Shipped));
        }

        /// <summary>
        /// Cancels the order.
        /// </summary>
        /// <param name="userId">User performing the cancellation.</param>
        /// <param name="reason">Reason for cancellation.</param>
        public void Cancel(Guid userId, string reason)
        {
            if (Status == SalesOrderStatus.Shipped || Status == SalesOrderStatus.Completed)
            {
                throw new InvalidOperationException("Cannot cancel an order that has already been shipped or completed.");
            }

            ApplyChange(new SalesOrderCancelled(Id, userId, reason));
        }

        /// <inheritdoc />
        protected override void When(IDomainEvent @event)
        {
            switch (@event)
            {
                case SalesOrderCreated_v1 e:
                    Id = e.AggregateId;
                    TenantId = e.TenantId;
                    CustomerId = e.CustomerId;
                    QuoteId = e.QuoteId;
                    OrderDate = e.OrderDate;
                    ShippingAddress = e.ShippingAddress;
                    BillingAddress = e.BillingAddress;
                    Status = SalesOrderStatus.PendingShipping;
                    _lineItems.AddRange(e.LineItems);
                    break;

                case SalesOrderCreated_v2 e:
                    Id = e.AggregateId;
                    TenantId = e.TenantId;
                    CustomerId = e.CustomerId;
                    QuoteId = e.QuoteId;
                    OrderDate = e.OrderDate;
                    ShippingAddress = e.ShippingAddress;
                    BillingAddress = e.BillingAddress;
                    Status = SalesOrderStatus.PendingShipping;
                    _lineItems.AddRange(e.LineItems);
                    DiscountCode = e.DiscountCode;
                    break;

                case SalesOrderStatusChanged e:
                    Status = e.NewStatus;
                    break;

                case SalesOrderBilledEvent _:
                    Status = SalesOrderStatus.Billed;
                    break;

                case SalesOrderCancelled _:
                    Status = SalesOrderStatus.Cancelled;
                    break;
            }
        }

        /// <inheritdoc />
        public override Snapshot? CreateSnapshot() => null;

        /// <inheritdoc />
        public override void RestoreFromSnapshot(Snapshot? snapshot) { }
    }
}
