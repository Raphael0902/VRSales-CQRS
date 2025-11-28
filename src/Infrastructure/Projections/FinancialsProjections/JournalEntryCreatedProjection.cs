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
using System.Threading.Tasks;

using StorIA.Core.Domain.ReadModels;
using StorIA.Core.Domain.Events.Financials;
using StorIA.Infrastructure.Persistence.EntityFrameworkCore;

namespace StorIA.Infrastructure.Projections.FinancialsProjections
{
    public class JournalEntryCreatedProjection : IProjection<JournalEntryCreated>
    {
        private readonly AppDbContext _context;

        public JournalEntryCreatedProjection(AppDbContext context)
        {
            _context = context;
        }

        public Task Handle(JournalEntryCreated @event)
        {
            var journalEntryReadModel = new JournalEntryReadModel
            {
                Id = @event.AggregateId,
                TenantId = @event.TenantId,
                Date = @event.Date,
                Description = @event.Description
            };

            _context.Set<JournalEntryReadModel>().Add(journalEntryReadModel);

            // The ProjectionProcessingService will call SaveChangesAsync.
            return Task.CompletedTask;
        }
    }
}
