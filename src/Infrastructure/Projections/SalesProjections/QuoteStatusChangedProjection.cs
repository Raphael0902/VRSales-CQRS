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

using Microsoft.EntityFrameworkCore;

using StorIA.Core.Domain.ReadModels;
using StorIA.Core.Domain.Events.Sales;
using StorIA.Infrastructure.Persistence.EntityFrameworkCore;

namespace StorIA.Infrastructure.Projections.SalesProjections
{
    public class QuoteStatusChangedProjection : IProjection<QuoteStatusChanged>
    {
        private readonly AppDbContext _context;

        public QuoteStatusChangedProjection(AppDbContext context)
        {
            _context = context;
        }

        public async Task Handle(QuoteStatusChanged @event)
        {
            var quoteReadModel = await _context.Set<QuoteReadModel>()
                .FirstOrDefaultAsync(q => q.Id == @event.AggregateId);

            if (quoteReadModel != null)
            {
                quoteReadModel.Status = @event.NewStatus;
            }
            // If not found, it might be a race condition. A more robust system
            // would have retry logic. For now, we silently ignore.
        }
    }
}
