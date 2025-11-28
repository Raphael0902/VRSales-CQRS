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

using StorIA.Core.Domain.Entities;
using StorIA.Core.Domain.ReadModels;
using StorIA.Core.Domain.Events.Sales;
using StorIA.Infrastructure.Persistence.EntityFrameworkCore;

namespace StorIA.Infrastructure.Projections.SalesProjections
{
    public class SalesOrderCreatedProjection : IProjection<SalesOrderCreated_v1>, IProjection<SalesOrderCreated_v2>
    {
        private readonly AppDbContext _context;

        public SalesOrderCreatedProjection(AppDbContext context)
        {
            _context = context;
        }

        public Task Handle(SalesOrderCreated_v1 @event)
        {
            return HandleInternal(@event.AggregateId, @event.TenantId, @event.CustomerId, @event.QuoteId, @event.OrderDate, @event.ShippingAddress, @event.BillingAddress, @event.LineItems);
        }

        public Task Handle(SalesOrderCreated_v2 @event)
        {
            return HandleInternal(@event.AggregateId, @event.TenantId, @event.CustomerId, @event.QuoteId, @event.OrderDate, @event.ShippingAddress, @event.BillingAddress, @event.LineItems);
        }

        private async Task HandleInternal(Guid aggregateId, Guid tenantId, Guid customerId, Guid quoteId, DateTime orderDate, Address shippingAddress, Address billingAddress, IReadOnlyCollection<SalesOrderLineItem> lineItems)
        {
            var customer = await _context.Set<CustomerReadModel>()
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == customerId);

            var salesOrderReadModel = new SalesOrderReadModel
            {
                Id = aggregateId,
                TenantId = tenantId,
                CustomerId = customerId,
                CustomerName = customer?.Name ?? "N/A",
                QuoteId = quoteId,
                OrderDate = orderDate,
                Status = Core.Domain.Enums.SalesOrderStatus.PendingShipping,
                TotalAmount = lineItems.Sum(li => li.TotalPrice),

                // Flattening Address object for the read model
                ShippingAddress_Street = shippingAddress.Street,
                ShippingAddress_City = shippingAddress.City,
                ShippingAddress_State = shippingAddress.State,
                ShippingAddress_PostalCode = shippingAddress.PostalCode,

                BillingAddress_Street = billingAddress.Street,
                BillingAddress_City = billingAddress.City,
                BillingAddress_State = billingAddress.State,
                BillingAddress_PostalCode = billingAddress.PostalCode,

                LineItems = lineItems.Select(li => new SalesOrderLineItemReadModel
                {
                    Id = li.Id,
                    SalesOrderId = aggregateId,
                    ItemId = li.ItemId,
                    Description = li.Description,
                    Quantity = li.Quantity,
                    UnitPrice = li.UnitPrice,
                    TotalPrice = li.TotalPrice
                }).ToList()
            };

            _context.Set<SalesOrderReadModel>().Add(salesOrderReadModel);

            // The ProjectionProcessingService will call SaveChangesAsync.
        }
    }
}
