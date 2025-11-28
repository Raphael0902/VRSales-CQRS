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
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using MediatR;

using StorIA.Core.Application.Interfaces;
using StorIA.Core.Application.Interfaces.Monitoring;
using StorIA.Core.Application.Sales.Commands;
using StorIA.Core.Domain.Entities;
using StorIA.Core.Domain.Enums;

namespace StorIA.Core.Application.Sales.Handlers
{
    public class CreateSalesOrderFromQuoteCommandHandler : IRequestHandler<CreateSalesOrderFromQuoteCommand, Guid>
    {
        private readonly IAggregateRepository<Quote> _quoteRepository;
        private readonly IAggregateRepository<SalesOrder> _salesOrderRepository;
        private readonly IAppMetrics _appMetrics;

        public CreateSalesOrderFromQuoteCommandHandler(
            IAggregateRepository<Quote> quoteRepository,
            IAggregateRepository<SalesOrder> salesOrderRepository,
            IAppMetrics appMetrics)
        {
            _quoteRepository = quoteRepository;
            _salesOrderRepository = salesOrderRepository;
            _appMetrics = appMetrics;
        }

        public async Task<Guid> Handle(CreateSalesOrderFromQuoteCommand request, CancellationToken cancellationToken)
        {
            var quote = await _quoteRepository.GetByIdAsync(request.QuoteId);

            if (quote == null || quote.Id == Guid.Empty) // Aggregates are structs, check for default value
            {
                throw new InvalidOperationException($"Quote with ID {request.QuoteId} not found.");
            }

            if (quote.Status != QuoteStatus.Accepted)
            {
                throw new InvalidOperationException("Only an accepted quote can be converted to a sales order.");
            }

            var salesOrderLineItems = quote.LineItems
                .Select(li => new SalesOrderLineItem(li.ItemId, li.Description, li.Quantity, li.UnitPrice))
                .ToList();

            var salesOrder = SalesOrder.Create(
                request.TenantId,
                quote.CustomerId,
                request.QuoteId,
                DateTime.UtcNow,
                request.ShippingAddress,
                request.BillingAddress,
                salesOrderLineItems,
                "SUMMER25" // Example discount code
            );

            await _salesOrderRepository.SaveAsync(salesOrder);

            _appMetrics.IncrementSalesOrdersCreated();

            return salesOrder.Id;
        }
    }
}
