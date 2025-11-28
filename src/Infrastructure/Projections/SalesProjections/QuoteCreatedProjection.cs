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
using System.Linq;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;

using StorIA.Core.Domain.ReadModels;
using StorIA.Core.Domain.Events.Sales;
using StorIA.Infrastructure.Persistence.EntityFrameworkCore;

namespace StorIA.Infrastructure.Projections.SalesProjections
{
    public class QuoteCreatedProjection : IProjection<QuoteCreated>
    {
        private readonly AppDbContext _context;

        public QuoteCreatedProjection(AppDbContext context)
        {
            _context = context;
        }

        public async Task Handle(QuoteCreated @event)
        {
            // Denormalize customer name for query efficiency
            var customer = await _context.Set<CustomerReadModel>()
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == @event.CustomerId);

            var quoteReadModel = new QuoteReadModel
            {
                Id = @event.AggregateId,
                TenantId = @event.TenantId,
                CustomerId = @event.CustomerId,
                CustomerName = customer?.Name ?? "N/A", // Handle case where customer might not be projected yet
                IssueDate = @event.IssueDate,
                ValidUntil = @event.ValidUntil,
                Status = StorIA.Core.Domain.Enums.QuoteStatus.Draft,
                TotalAmount = @event.LineItems.Sum(li => li.TotalPrice),
                LineItems = @event.LineItems.Select(li => new QuoteLineItemReadModel
                {
                    Id = li.Id,
                    QuoteId = @event.AggregateId,
                    ItemId = li.ItemId,
                    Description = li.Description,
                    Quantity = li.Quantity,
                    UnitPrice = li.UnitPrice,
                    TotalPrice = li.TotalPrice
                }).ToList()
            };

            _context.Set<QuoteReadModel>().Add(quoteReadModel);

            // The ProjectionProcessingService will call SaveChangesAsync.
        }
    }
}
