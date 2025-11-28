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
using StorIA.Core.Domain.Events.Sales;
using StorIA.Infrastructure.Persistence.EntityFrameworkCore;

namespace StorIA.Infrastructure.Projections.SalesProjections
{
    public class CustomerCreatedProjection : IProjection<CustomerCreated>
    {
        private readonly AppDbContext _context;

        public CustomerCreatedProjection(AppDbContext context)
        {
            _context = context;
        }

        public Task Handle(CustomerCreated @event)
        {
            var customerReadModel = new CustomerReadModel
            {
                Id = @event.AggregateId,
                TenantId = @event.TenantId,
                Name = @event.Name,
                TaxId = @event.TaxId,
                IsActive = @event.IsActive,

                BillingStreet = @event.BillingAddress.Street,
                BillingCity = @event.BillingAddress.City,
                BillingState = @event.BillingAddress.State,
                BillingPostalCode = @event.BillingAddress.PostalCode,
                BillingCountry = @event.BillingAddress.Country,

                ShippingStreet = @event.ShippingAddress.Street,
                ShippingCity = @event.ShippingAddress.City,
                ShippingState = @event.ShippingAddress.State,
                ShippingPostalCode = @event.ShippingAddress.PostalCode,
                ShippingCountry = @event.ShippingAddress.Country
            };

            _context.Set<CustomerReadModel>().Add(customerReadModel);

            // The ProjectionProcessingService will call SaveChangesAsync.
            return Task.CompletedTask;
        }
    }
}
