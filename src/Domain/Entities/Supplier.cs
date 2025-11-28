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

namespace StorIA.Core.Domain.Entities
{
    /// <summary>
    /// Represents a vendor or supplier entity.
    /// </summary>
    /// <remarks>
    /// Aggregate Root managing supplier contact info and agreements.
    /// </remarks>
    public class Supplier : AggregateRoot
    {
        /// <summary>
        /// Identifier of the tenant.
        /// </summary>
        public Guid TenantId { get; private set; }

        /// <summary>
        /// Official name of the supplier.
        /// </summary>
        public string Name { get; private set; } = string.Empty;

        /// <summary>
        /// Primary email for communication/orders.
        /// </summary>
        public string ContactEmail { get; private set; } = string.Empty;

        /// <summary>
        /// Agreed payment terms (e.g., "Net30").
        /// </summary>
        public string PaymentTerms { get; private set; } = string.Empty;

        /// <summary>
        /// Required for ORM.
        /// </summary>
        public Supplier() { }

        /// <summary>
        /// Registers a new supplier.
        /// </summary>
        /// <param name="tenantId">Tenant scope.</param>
        /// <param name="name">Supplier name.</param>
        /// <param name="contactEmail">Contact email.</param>
        /// <param name="paymentTerms">Payment terms code.</param>
        /// <returns>New <see cref="Supplier"/>.</returns>
        public static Supplier Create(Guid tenantId, string name, string contactEmail, string paymentTerms)
        {
            var supplier = new Supplier();
            var id = Guid.NewGuid();
            supplier.ApplyChange(new SupplierCreated_v1(id, tenantId, name, contactEmail, paymentTerms));
            return supplier;
        }

        /// <inheritdoc />
        protected override void When(IDomainEvent @event)
        {
            switch (@event)
            {
                case SupplierCreated_v1 e:
                    Id = e.AggregateId;
                    TenantId = e.TenantId;
                    Name = e.Name;
                    ContactEmail = e.ContactEmail;
                    PaymentTerms = e.PaymentTerms;
                    break;
            }
        }

        /// <inheritdoc />
        public override Snapshot? CreateSnapshot() => null;

        /// <inheritdoc />
        public override void RestoreFromSnapshot(Snapshot? snapshot) { }
    }
}
