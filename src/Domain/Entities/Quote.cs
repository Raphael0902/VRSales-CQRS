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
    /// Represents a sales quotation provided to a potential customer.
    /// </summary>
    /// <remarks>
    /// Aggregate Root managing the negotiation phase before a Sales Order is created.
    /// </remarks>
    public class Quote : AggregateRoot
    {
        /// <summary>
        /// Identifier of the tenant.
        /// </summary>
        public Guid TenantId { get; private set; }

        /// <summary>
        /// Foreign key referencing the potential customer.
        /// </summary>
        public Guid CustomerId { get; private set; }

        /// <summary>
        /// Date the quote was issued.
        /// </summary>
        public DateTime IssueDate { get; private set; }

        /// <summary>
        /// Date when the quote offer expires.
        /// </summary>
        public DateTime ValidUntil { get; private set; }

        /// <summary>
        /// Current status of the quote.
        /// </summary>
        public QuoteStatus Status { get; private set; }

        /// <summary>
        /// Total value of the quote.
        /// </summary>
        public decimal TotalAmount => _lineItems.Sum(li => li.TotalPrice);

        /// <summary>
        /// Internal line item collection.
        /// </summary>
        private readonly List<QuoteLineItem> _lineItems = new List<QuoteLineItem>();

        /// <summary>
        /// Items included in the quote.
        /// </summary>
        public IReadOnlyCollection<QuoteLineItem> LineItems => _lineItems.AsReadOnly();

        /// <summary>
        /// Required for ORM.
        /// </summary>
#pragma warning disable CS8618
        public Quote() { }
#pragma warning restore CS8618

        /// <summary>
        /// Creates a new quote.
        /// </summary>
        public static Quote Create(Guid tenantId, Guid customerId, DateTime validUntil, IEnumerable<QuoteLineItem> lineItems)
        {
            if (!lineItems.Any())
            {
                throw new InvalidOperationException("A quote must have at least one line item.");
            }

            var quote = new Quote();
            var id = Guid.NewGuid();
            var issueDate = DateTime.UtcNow;

            quote.ApplyChange(new QuoteCreated(id, tenantId, customerId, issueDate, validUntil, lineItems.ToList()));

            return quote;
        }

        /// <summary>
        /// Sends the quote to the customer.
        /// </summary>
        public void Send()
        {
            if (Status != QuoteStatus.Draft)
            {
                throw new InvalidOperationException("Only a draft quote can be sent.");
            }
            ApplyChange(new QuoteStatusChanged(this.Id, QuoteStatus.Sent));
        }

        /// <summary>
        /// Marks the quote as accepted by the customer.
        /// </summary>
        public void Accept()
        {
            if (Status != QuoteStatus.Sent)
            {
                throw new InvalidOperationException("Only a sent quote can be accepted.");
            }
            ApplyChange(new QuoteStatusChanged(this.Id, QuoteStatus.Accepted));
        }

        /// <summary>
        /// Marks the quote as rejected by the customer.
        /// </summary>
        public void Reject()
        {
            if (Status != QuoteStatus.Sent)
            {
                throw new InvalidOperationException("Only a sent quote can be rejected.");
            }
            ApplyChange(new QuoteStatusChanged(this.Id, QuoteStatus.Rejected));
        }

        /// <inheritdoc />
        protected override void When(IDomainEvent @event)
        {
            switch (@event)
            {
                case QuoteCreated e:
                    Id = e.AggregateId;
                    TenantId = e.TenantId;
                    CustomerId = e.CustomerId;
                    IssueDate = e.IssueDate;
                    ValidUntil = e.ValidUntil;
                    Status = QuoteStatus.Draft; // Always starts as Draft
                    _lineItems.AddRange(e.LineItems);
                    break;

                case QuoteStatusChanged e:
                    Status = e.NewStatus;
                    break;
            }
        }

        /// <inheritdoc />
        public override Snapshot? CreateSnapshot() => null;

        /// <inheritdoc />
        public override void RestoreFromSnapshot(Snapshot? snapshot) { }
    }
}
