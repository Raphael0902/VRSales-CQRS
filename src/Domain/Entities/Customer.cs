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
using StorIA.Core.Domain.Events.Sales;
using StorIA.Core.Domain.Snapshots;

namespace StorIA.Core.Domain.Entities
{
    /// <summary>
    /// Represents a customer or client entity.
    /// </summary>
    /// <remarks>
    /// Aggregate Root for CRM functionality. Stores billing/shipping details and tax info.
    /// </remarks>
    public class Customer : AggregateRoot
    {
        /// <summary>
        /// Identifier of the tenant.
        /// </summary>
        public Guid TenantId { get; private set; }

        /// <summary>
        /// Customer's legal or display name.
        /// </summary>
        public string Name { get; private set; } = string.Empty;

        /// <summary>
        /// Tax Identification Number (e.g., VAT, EIN).
        /// </summary>
        public string TaxId { get; private set; } = string.Empty;

        /// <summary>
        /// Primary billing address.
        /// </summary>
        public Address BillingAddress { get; private set; } = null!;

        /// <summary>
        /// Primary shipping address.
        /// </summary>
        public Address ShippingAddress { get; private set; } = null!;

        /// <summary>
        /// Indicates if the customer can place orders.
        /// </summary>
        public bool IsActive { get; private set; }

        /// <summary>
        /// Required for ORM.
        /// </summary>
        public Customer() { }

        /// <summary>
        /// Creates a new customer.
        /// </summary>
        /// <param name="tenantId">Tenant scope.</param>
        /// <param name="name">Customer name.</param>
        /// <param name="taxId">Tax ID.</param>
        /// <param name="billingAddress">Billing address.</param>
        /// <param name="shippingAddress">Shipping address.</param>
        /// <returns>New <see cref="Customer"/>.</returns>
        public static Customer Create(Guid tenantId, string name, string taxId, Address billingAddress, Address shippingAddress)
        {
            var customer = new Customer();
            var id = Guid.NewGuid();
            customer.ApplyChange(new CustomerCreated(id, tenantId, name, taxId, billingAddress, shippingAddress, true));
            return customer;
        }

        /// <inheritdoc />
        protected override void When(IDomainEvent @event)
        {
            switch (@event)
            {
                case CustomerCreated e:
                    Id = e.AggregateId;
                    TenantId = e.TenantId;
                    Name = e.Name;
                    TaxId = e.TaxId;
                    BillingAddress = e.BillingAddress;
                    ShippingAddress = e.ShippingAddress;
                    IsActive = e.IsActive;
                    break;
            }
        }

        /// <inheritdoc />
        public override Snapshot? CreateSnapshot() => null;

        /// <inheritdoc />
        public override void RestoreFromSnapshot(Snapshot? snapshot) { }
    }
}
