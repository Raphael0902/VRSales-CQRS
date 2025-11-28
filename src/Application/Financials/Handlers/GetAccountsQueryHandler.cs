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
using StorIA.Core.Application.Financials.Queries;
using StorIA.Core.Application.Interfaces;

namespace StorIA.Core.Application.Financials.Handlers
{
    /// <summary>
    /// Handles the <see cref="GetAccountsQuery"/> to retrieve a paginated list of financial accounts.
    /// </summary>
    public class GetAccountsQueryHandler : IRequestHandler<GetAccountsQuery, PagedResult<AccountDto>>
    {
        private readonly IAccountReadModelRepository _repository;

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAccountsQueryHandler"/> class.
        /// </summary>
        /// <param name="repository">The repository for accessing account read models.</param>
        public GetAccountsQueryHandler(IAccountReadModelRepository repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// Handles the query to get a paginated list of accounts.
        /// </summary>
        /// <param name="request">The query containing pagination parameters.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A paginated result of account DTOs.</returns>
        public async Task<PagedResult<AccountDto>> Handle(GetAccountsQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetAccountsAsync(request);
        }
    }
}
