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
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using MediatR;

using StorIA.Core.Application.Interfaces;
using StorIA.Core.Application.Sales.Commands;
using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Application.Sales.Handlers
{
    public class AcceptQuoteCommandHandler : IRequestHandler<AcceptQuoteCommand>
    {
        private readonly IAggregateRepository<Quote> _repository;

        public AcceptQuoteCommandHandler(IAggregateRepository<Quote> repository)
        {
            _repository = repository;
        }

        public async Task Handle(AcceptQuoteCommand request, CancellationToken cancellationToken)
        {
            var quote = await _repository.GetByIdAsync(request.QuoteId);

            if (quote == null)
            {
                throw new KeyNotFoundException($"Quote with ID {request.QuoteId} not found.");
            }

            quote.Accept();

            await _repository.SaveAsync(quote);
        }
    }
}
