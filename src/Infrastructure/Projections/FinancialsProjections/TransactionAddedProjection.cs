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
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;

using StorIA.Core.Domain.ReadModels;
using StorIA.Core.Domain.Events.Financials;
using StorIA.Infrastructure.Persistence.EntityFrameworkCore;

namespace StorIA.Infrastructure.Projections.FinancialsProjections
{
    public class TransactionAddedProjection : IProjection<TransactionAddedToJournalEntry>
    {
        private readonly AppDbContext _context;

        public TransactionAddedProjection(AppDbContext context)
        {
            _context = context;
        }

        public async Task Handle(TransactionAddedToJournalEntry @event)
        {
            // Step 1: Find the parent Journal Entry Read Model
            var journalEntry = await _context.Set<JournalEntryReadModel>()
                .AsNoTracking()
                .FirstOrDefaultAsync(je => je.Id == @event.AggregateId);

            // Step 2: Find the related Account Read Model
            var account = await _context.Set<AccountReadModel>()
                .FirstOrDefaultAsync(a => a.Id == @event.AccountId);

            if (journalEntry == null || account == null)
            {
                // This indicates a potential event ordering issue. In a distributed system,
                // we would implement a retry mechanism or use a transactional outbox pattern.
                // For now, we'll log this as a warning and skip the projection.
                // A proper implementation should handle this more gracefully.
                Console.WriteLine($"Warning: Could not find JournalEntryReadModel or AccountReadModel for transaction in Journal Entry {@event.AggregateId}.");
                return;
            }

            // Step 3: Update the account's balance
            account.CurrentBalance += (@event.Debit - @event.Credit);

            // Step 4: Create the new General Ledger entry
            var ledgerEntry = new GeneralLedgerReadModel
            {
                TransactionId = Guid.NewGuid(), // This is the ID of the read model entry itself
                TenantId = journalEntry.TenantId, // Carry over TenantId for multi-tenancy
                JournalEntryId = @event.AggregateId,
                Date = journalEntry.Date,
                Description = journalEntry.Description,
                AccountId = @event.AccountId,
                AccountName = account.Name,
                AccountCode = account.Code,
                Debit = @event.Debit,
                Credit = @event.Credit
            };

            _context.Set<GeneralLedgerReadModel>().Add(ledgerEntry);

            // The ProjectionProcessingService will handle calling SaveChangesAsync.
        }
    }
}
