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
using System.Threading;
using System.Threading.Tasks;

using MediatR;

using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Application.Sales.Queries;

namespace StorIA.Core.Application.Sales.Handlers
{
    public class GetQuotesQueryHandler : IRequestHandler<GetQuotesQuery, PagedResult<QuoteDto>>
    {
        private readonly IQuoteReadModelRepository _repository;

        public GetQuotesQueryHandler(IQuoteReadModelRepository repository)
        {
            _repository = repository;
        }

        public async Task<PagedResult<QuoteDto>> Handle(GetQuotesQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetQuotesAsync(request);
        }
    }
}
