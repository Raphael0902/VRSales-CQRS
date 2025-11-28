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
using StorIA.Core.Domain.Events.Financials;
using StorIA.Infrastructure.Persistence.EntityFrameworkCore;

namespace StorIA.Infrastructure.Projections.FinancialsProjections
{
    public class InvoiceCreatedProjection : IProjection<InvoiceCreated>
    {
        private readonly AppDbContext _context;

        public InvoiceCreatedProjection(AppDbContext context)
        {
            _context = context;
        }

        public async Task Handle(InvoiceCreated @event)
        {
            // Denormalize customer name for query efficiency
            var customer = await _context.Set<CustomerReadModel>()
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == @event.CustomerId);

            var invoiceReadModel = new InvoiceReadModel
            {
                Id = @event.AggregateId,
                TenantId = @event.TenantId,
                SalesOrderId = @event.SalesOrderId,
                CustomerId = @event.CustomerId,
                CustomerName = customer?.Name ?? "N/A",
                IssueDate = @event.IssueDate,
                DueDate = @event.DueDate,
                Status = StorIA.Core.Domain.Enums.InvoiceStatus.Issued,
                TotalAmount = @event.TotalAmount,
                LineItems = @event.LineItems.Select(li => new InvoiceLineItemReadModel
                {
                    Id = li.Id,
                    InvoiceId = @event.AggregateId,
                    ItemId = li.ItemId,
                    Description = li.Description,
                    Quantity = li.Quantity,
                    UnitPrice = li.UnitPrice,
                    TotalPrice = li.TotalPrice
                }).ToList()
            };

            _context.Set<InvoiceReadModel>().Add(invoiceReadModel);

            // The ProjectionProcessingService will call SaveChangesAsync.
        }
    }
}
