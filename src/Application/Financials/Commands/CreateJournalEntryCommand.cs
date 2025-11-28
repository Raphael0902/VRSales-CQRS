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

using MediatR;

namespace StorIA.Core.Application.Financials.Commands
{
    /// <summary>
    /// Represents a command to create a new journal entry in the general ledger.
    /// </summary>
    /// <param name="TenantId">The ID of the tenant for which the entry is being created.</param>
    /// <param name="Date">The date of the journal entry.</param>
    /// <param name="Description">A description of the overall transaction.</param>
    /// <param name="Transactions">A list of transaction lines (debits and credits) that make up the entry.</param>
    /// <remarks>
    /// This command encapsulates a complete, balanced double-entry accounting transaction.
    /// The handler for this command will validate that the sum of debits equals the sum of credits
    /// before creating the <see cref="Core.Domain.Entities.JournalEntry"/> and its associated
    /// <see cref="Core.Domain.Entities.Transaction"/> entities.
    /// </remarks>
    public record CreateJournalEntryCommand(
        Guid TenantId,
        DateTime Date,
        string Description,
        List<CreateJournalEntryCommand.TransactionLine> Transactions
    ) : IRequest
    {
        /// <summary>Gets or sets a correlation ID to link this journal entry to a broader business process.</summary>
        public Guid CorrelationId { get; set; }

        /// <summary>
        /// Represents a single line in a journal entry, containing either a debit or a credit.
        /// </summary>
        /// <param name="AccountId">The ID of the account to be debited or credited.</param>
        /// <param name="Debit">The debit amount. Should be zero if this is a credit line.</param>
        /// <param name="Credit">The credit amount. Should be zero if this is a debit line.</param>
        public record TransactionLine(
            Guid AccountId,
            decimal Debit,
            decimal Credit
        );
    }
}
