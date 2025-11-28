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
    /// Handles the <see cref="CreateAccountCommand"/> to create a new financial account.
    /// </summary>
    public class CreateAccountCommandHandler : IRequestHandler<CreateAccountCommand, Guid>
    {
        private readonly IAggregateRepository<Account> _repository;

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAccountCommandHandler"/> class.
        /// </summary>
        /// <param name="repository">The repository for persisting account aggregates.</param>
        public CreateAccountCommandHandler(IAggregateRepository<Account> repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// Handles the command to create a new account.
        /// </summary>
        /// <param name="request">The command containing the details of the account to create.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>The unique identifier of the newly created account.</returns>
        public async Task<Guid> Handle(CreateAccountCommand request, CancellationToken cancellationToken)
        {
            var account = Account.Create(
                request.TenantId,
                request.Name,
                request.Code,
                request.Type,
                request.ParentAccountId
            );

            await _repository.SaveAsync(account);

            return account.Id;
        }
    }
}
