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
using StorIA.Core.Application.Sales.Commands;
using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Application.Sales.Handlers
{
    public class BillSalesOrderCommandHandler : IRequestHandler<BillSalesOrderCommand>
    {
        private readonly IAggregateRepository<SalesOrder> _repository;

        public BillSalesOrderCommandHandler(IAggregateRepository<SalesOrder> repository)
        {
            _repository = repository;
        }

        public async Task Handle(BillSalesOrderCommand request, CancellationToken cancellationToken)
        {
            var salesOrder = await _repository.GetByIdAsync(request.SalesOrderId);

            if (salesOrder == null || salesOrder.Id == Guid.Empty)
            {
                throw new InvalidOperationException($"Sales Order with ID {request.SalesOrderId} not found.");
            }

            salesOrder.Bill(request.UserId);

            // The SaveAsync method will persist the new events.
            // A separate infrastructure component (like the UnitOfWork or an outbox processor)
            // is responsible for publishing these events to a message broker.
            await _repository.SaveAsync(salesOrder);
        }
    }
}
