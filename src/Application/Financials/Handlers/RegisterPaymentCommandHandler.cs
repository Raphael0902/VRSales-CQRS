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
using System.Threading;
using System.Threading.Tasks;

using MediatR;

using StorIA.Core.Application.Financials.Commands;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Application.Financials.Handlers
{
    /// <summary>
    /// Handles the <see cref="RegisterPaymentCommand"/> to record a payment against an invoice.
    /// </summary>
    public class RegisterPaymentCommandHandler : IRequestHandler<RegisterPaymentCommand>
    {
        private readonly IAggregateRepository<Invoice> _repository;

        /// <summary>
        /// Initializes a new instance of the <see cref="RegisterPaymentCommandHandler"/> class.
        /// </summary>
        /// <param name="repository">The repository for accessing and persisting invoice aggregates.</param>
        public RegisterPaymentCommandHandler(IAggregateRepository<Invoice> repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// Handles the command to register a payment.
        /// </summary>
        /// <param name="request">The command containing the payment details.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task that represents the asynchronous handling operation.</returns>
        /// <exception cref="Common.Exceptions.NotFoundException">Thrown if the specified invoice is not found.</exception>
        public async Task Handle(RegisterPaymentCommand request, CancellationToken cancellationToken)
        {
            var invoice = await _repository.GetByIdAsync(request.InvoiceId);

            if (invoice == null || invoice.Id == Guid.Empty)
            {
                throw new Common.Exceptions.NotFoundException(nameof(Invoice), request.InvoiceId);
            }

            invoice.Pay(request.UserId, request.AmountPaid);

            await _repository.SaveAsync(invoice);
        }
    }
}
