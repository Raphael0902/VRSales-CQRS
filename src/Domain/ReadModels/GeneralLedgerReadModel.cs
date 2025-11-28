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
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StorIA.Core.Domain.ReadModels
{
    /// <summary>
    /// A denormalized read model representing an entry in the General Ledger.
    /// </summary>
    /// <remarks>
    /// Provides a flattened view of financial transactions for reporting and auditing.
    /// </remarks>
    [Table("GeneralLedgerReadModel")]
    public class GeneralLedgerReadModel
    {
        /// <summary>
        /// Gets or sets the unique identifier of the transaction within the ledger.
        /// </summary>
        [Key]
        public Guid TransactionId { get; set; }

        /// <summary>
        /// Gets or sets the tenant identifier.
        /// </summary>
        public Guid TenantId { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the parent journal entry.
        /// </summary>
        public Guid JournalEntryId { get; set; }

        /// <summary>
        /// Gets or sets the date of the transaction.
        /// </summary>
        public DateTime Date { get; set; }

        /// <summary>
        /// Gets or sets the description of the transaction.
        /// </summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the identifier of the affected account.
        /// </summary>
        public Guid AccountId { get; set; }

        /// <summary>
        /// Gets or sets the name of the affected account.
        /// </summary>
        /// <remarks>Denormalized for reporting.</remarks>
        public string AccountName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the code of the affected account.
        /// </summary>
        public string AccountCode { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the debit amount.
        /// </summary>
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Debit { get; set; }

        /// <summary>
        /// Gets or sets the credit amount.
        /// </summary>
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Credit { get; set; }
    }
}
