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

namespace StorIA.Core.Application.DTOs
{
    /// <summary>
    /// Represents a Data Transfer Object for a single, denormalized entry in the general ledger.
    /// </summary>
    /// <remarks>
    /// This is a read-model DTO, designed for efficiently querying and displaying the ledger.
    /// A projection is responsible for creating these entries from financial domain events.
    /// The record is immutable (`init`-only properties) and includes denormalized account
    /// information (name and code) to avoid joins when fetching ledger history.
    /// </remarks>
    public record GeneralLedgerEntryDto
    {
        /// <summary>Gets the unique identifier for the overall transaction.</summary>
        public Guid TransactionId { get; init; }

        /// <summary>Gets the identifier for the specific journal entry this line belongs to.</summary>
        public Guid JournalEntryId { get; init; }

        /// <summary>Gets the date and time of the transaction.</summary>
        public DateTime Date { get; init; }

        /// <summary>Gets the description of the transaction.</summary>
        public string Description { get; init; } = string.Empty;

        /// <summary>Gets the ID of the account affected by this entry.</summary>
        public Guid AccountId { get; init; }

        /// <summary>Gets the denormalized name of the affected account at the time of the transaction.</summary>
        public string AccountName { get; init; } = string.Empty;

        /// <summary>Gets the denormalized code of the affected account at the time of the transaction.</summary>
        public string AccountCode { get; init; } = string.Empty;

        /// <summary>Gets the debit amount for this entry. Will be zero if it's a credit entry.</summary>
        public decimal Debit { get; init; }

        /// <summary>Gets the credit amount for this entry. Will be zero if it's a debit entry.</summary>
        public decimal Credit { get; init; }

        /// <summary>Gets the calculated running balance of the account immediately after this transaction.</summary>
        public decimal BalanceAfterTransaction { get; init; }
    }
}
