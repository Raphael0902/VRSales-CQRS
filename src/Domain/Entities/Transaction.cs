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

namespace StorIA.Core.Domain.Entities
{
    /// <summary>
    /// Represents a single line (split) within a double-entry accounting journal entry.
    /// </summary>
    /// <remarks>
    /// This is a child entity of <see cref="JournalEntry"/>. It must always carry either a
    /// Debit or a Credit value, but never both (enforced by constructor).
    /// </remarks>
    public class Transaction : BaseEntity
    {
        /// <summary>
        /// Foreign key referencing the <see cref="Account"/> affected by this transaction.
        /// </summary>
        public Guid AccountId { get; private set; }

        /// <summary>
        /// The monetary value debited from the account.
        /// </summary>
        /// <value>Non-negative decimal. Zero if this is a credit transaction.</value>
        public decimal Debit { get; private set; }

        /// <summary>
        /// The monetary value credited to the account.
        /// </summary>
        /// <value>Non-negative decimal. Zero if this is a debit transaction.</value>
        public decimal Credit { get; private set; }

        /// <summary>
        /// Private constructor for ORM materialization.
        /// </summary>
        private Transaction() { }

        /// <summary>
        /// Creates a new transaction line.
        /// </summary>
        /// <param name="accountId">The target account identifier.</param>
        /// <param name="debit">The debit amount (must be >= 0).</param>
        /// <param name="credit">The credit amount (must be >= 0).</param>
        /// <exception cref="ArgumentException">
        /// Thrown if both values are negative, or if both are positive (mixed transaction lines not supported).
        /// </exception>
        public Transaction(Guid accountId, decimal debit, decimal credit)
        {
            if (debit < 0 || credit < 0)
            {
                throw new ArgumentException("Debit and credit amounts cannot be negative.");
            }
            if (debit > 0 && credit > 0)
            {
                throw new ArgumentException("A single transaction line cannot represent both a debit and a credit.");
            }

            Id = Guid.NewGuid();
            AccountId = accountId;
            Debit = debit;
            Credit = credit;
        }
    }
}
