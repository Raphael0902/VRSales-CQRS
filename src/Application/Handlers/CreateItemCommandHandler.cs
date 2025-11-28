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
using System.ComponentModel.DataAnnotations;
using System.Threading;
using System.Threading.Tasks;

using MediatR;

using StorIA.Core.Application.Commands;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Application.Handlers
{
    /// <summary>
    /// Handles the <see cref="CreateItemCommand"/> to create a new inventory item.
    /// </summary>
    public class CreateItemCommandHandler : IRequestHandler<CreateItemCommand, Guid>
    {
        private readonly IAggregateRepository<Item> _itemRepository;
        private readonly IItemReadModelRepository _itemReadModelRepository;
        private readonly IUserResolverService _userResolver;
        private readonly IDomainHookService _domainHookService;

        public CreateItemCommandHandler(
            IAggregateRepository<Item> itemRepository,
            IItemReadModelRepository itemReadModelRepository,
            IUserResolverService userResolver,
            IDomainHookService domainHookService)
        {
            _itemRepository = itemRepository;
            _itemReadModelRepository = itemReadModelRepository;
            _userResolver = userResolver;
            _domainHookService = domainHookService;
        }

        /// <summary>
        /// Handles the command to create a new item.
        /// </summary>
        /// <param name="command">The command containing the details of the item to create.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>The unique identifier of the newly created item.</returns>
        /// <exception cref="ValidationException">Thrown if an item with the same SKU already exists for the tenant.</exception>
        public async Task<Guid> Handle(CreateItemCommand command, CancellationToken cancellationToken)
        {
            var tenantId = _userResolver.GetTenantId();

            // 1. Validation: Check if the SKU already exists for this tenant in the read model for quick feedback.
            var skuExists = await _itemReadModelRepository.ExistsBySkuAsync(command.Sku, tenantId);
            if (skuExists)
            {
                throw new ValidationException($"An item with SKU '{command.Sku}' already exists for this tenant.");
            }

            // 2. Extensibility: Execute the 'before:CreateItem' hook. This allows custom scripts
            // to validate or modify the command data before the aggregate is created.
            var hookResult = await _domainHookService.TriggerHookAsync("before:CreateItem", command);
            var modifiedCommand = (hookResult as CreateItemCommand) ?? command;

            // 3. Creation: Create the new Item aggregate root.
            var newItemId = Guid.NewGuid();
            var item = new Item(
                newItemId,
                tenantId,
                modifiedCommand.Name,
                modifiedCommand.Sku,
                modifiedCommand.InitialQuantity
            );

            // 4. Persistence: Save the new aggregate. The repository is responsible for extracting
            // and persisting the domain events raised by the aggregate's creation.
            await _itemRepository.SaveAsync(item);

            // 5. Extensibility: Execute the 'after:CreateItem' hook. This allows custom scripts
            // to react to the creation of the new item, e.g., to send a notification or update an external system.
            await _domainHookService.TriggerHookAsync("after:CreateItem", item);

            return item.Id;
        }
    }
}
