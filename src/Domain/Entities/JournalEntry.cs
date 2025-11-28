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
using StorIA.Core.Domain.Events;
using StorIA.Core.Domain.Events.Financials;
using StorIA.Core.Domain.Snapshots;

namespace StorIA.Core.Domain.Entities
{
    /// <summary>
    /// Represents a complete record in the General Ledger, adhering to double-entry bookkeeping principles.
    /// </summary>
    /// <remarks>
    /// An Aggregate Root that guarantees the fundamental accounting equation: Total Debits = Total Credits.
    /// Validates balanced transactions upon creation.
    /// </remarks>
    public class JournalEntry : AggregateRoot
    {
        /// <summary>
        /// Identifier of the tenant owning this financial record.
        /// </summary>
        public Guid TenantId { get; private set; }

        /// <summary>
        /// The date the transaction occurred or was posted.
        /// </summary>
        public DateTime Date { get; private set; }

        /// <summary>
        /// Narrative description or memo explaining the transaction.
        /// </summary>
        public string Description { get; private set; }

        /// <summary>
        /// Internal collection of transaction lines (splits).
        /// </summary>
        private readonly List<Transaction> _transactions = new List<Transaction>();

        /// <summary>
        /// Read-only view of the transaction lines belonging to this entry.
        /// </summary>
        /// <remarks>
        /// Guaranteed to be balanced (Sum of Debits == Sum of Credits) and contain at least two lines.
        /// </remarks>
        public IReadOnlyCollection<Transaction> Transactions => _transactions.AsReadOnly();

        /// <summary>
        /// Public parameterless constructor required for reconstruction by the persistence layer.
        /// </summary>
#pragma warning disable CS8618
        public JournalEntry() { }
#pragma warning restore CS8618

        /// <summary>
        /// Factory method to create and validate a new balanced Journal Entry.
        /// </summary>
        /// <param name="tenantId">The tenant scope.</param>
        /// <param name="date">The posting date.</param>
        /// <param name="description">The transaction description.</param>
        /// <param name="transactions">The list of debit/credit lines.</param>
        /// <returns>A valid, balanced <see cref="JournalEntry"/> aggregate.</returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown if the entry has fewer than two lines or if debits do not equal credits.
        /// </exception>
        public static JournalEntry Create(Guid tenantId, DateTime date, string description, IEnumerable<Transaction> transactions)
        {
            // Invariant: Minimum 2 lines required for double-entry accounting.
            if (transactions.Count() < 2)
            {
                throw new InvalidOperationException("A journal entry must have at least two transaction lines.");
            }

            // Invariant: Accounting Equation Balance.
            var totalDebit = transactions.Sum(t => t.Debit);
            var totalCredit = transactions.Sum(t => t.Credit);
            if (totalDebit != totalCredit)
            {
                throw new InvalidOperationException("The total debit amount must equal the total credit amount.");
            }

            var entry = new JournalEntry();
            var id = Guid.NewGuid();

            entry.ApplyChange(new JournalEntryCreated(id, tenantId, date, description));

            foreach (var transaction in transactions)
            {
                entry.ApplyChange(new TransactionAddedToJournalEntry(id, transaction.AccountId, transaction.Debit, transaction.Credit));
            }

            return entry;
        }

        /// <inheritdoc />
        protected override void When(IDomainEvent @event)
        {
            switch (@event)
            {
                case JournalEntryCreated e:
                    Id = e.AggregateId;
                    TenantId = e.TenantId;
                    Date = e.Date;
                    Description = e.Description;
                    break;
                case TransactionAddedToJournalEntry e:
                    var transaction = new Transaction(e.AccountId, e.Debit, e.Credit);
                    _transactions.Add(transaction);
                    break;
            }
        }

        /// <inheritdoc />
        public override Snapshot? CreateSnapshot()
        {
            // Snapshotting strategy not currently implemented for JournalEntry.
            throw new NotImplementedException();
        }

        /// <inheritdoc />
        public override void RestoreFromSnapshot(Snapshot? snapshot)
        {
            // Snapshotting strategy not currently implemented for JournalEntry.
        }
    }
}
