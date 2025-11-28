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
using MediatR;
using StorIA.Core.Application.Features.Procurement.Commands;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;

namespace StorIA.Infrastructure.Handlers.Procurement;

/// <summary>
/// Handles the onboarding of a new Supplier into the system.
/// </summary>
public class CreateSupplierCommandHandler : IRequestHandler<CreateSupplierCommand, Guid>
{
    private readonly IAggregateRepository<Supplier> _repository;
    private readonly IUserResolverService _userResolver;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateSupplierCommandHandler"/>.
    /// </summary>
    public CreateSupplierCommandHandler(IAggregateRepository<Supplier> repository, IUserResolverService userResolver)
    {
        _repository = repository;
        _userResolver = userResolver;
    }

    /// <summary>
    /// Executes the command.
    /// </summary>
    /// <param name="request">The supplier details.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The unique ID of the created Supplier.</returns>
    public async Task<Guid> Handle(CreateSupplierCommand request, CancellationToken cancellationToken)
    {
        var tenantId = _userResolver.GetTenantId();

        var supplier = Supplier.Create(
            tenantId,
            request.Name,
            request.ContactEmail ?? string.Empty,
            request.PaymentTerms
        );

        await _repository.SaveAsync(supplier);

        return supplier.Id;
    }
}
