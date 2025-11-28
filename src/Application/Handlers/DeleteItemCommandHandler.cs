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
    /// Handles the <see cref="DeleteItemCommand"/> to mark an inventory item as deleted.
    /// </summary>
    /// <remarks>
    /// This handler implements a soft delete pattern. It loads the <see cref="Item"/> aggregate,
    /// calls its domain method to mark it as deleted (which raises a domain event), and then
    /// persists the changes. This ensures that the item's history is preserved.
    /// </remarks>
    public class DeleteItemCommandHandler : IRequestHandler<DeleteItemCommand>
    {
        private readonly IAggregateRepository<Item> _itemRepository;

        public DeleteItemCommandHandler(IAggregateRepository<Item> itemRepository)
        {
            _itemRepository = itemRepository;
        }

        public async Task Handle(DeleteItemCommand command, CancellationToken cancellationToken)
        {
            var item = await _itemRepository.GetByIdAsync(command.Id);
            if (item == null || item.IsDeleted)
            {
                // Treating an already-deleted item as "not found" makes the operation idempotent.
                throw new ValidationException("Item not found.");
            }

            // Invoke the domain logic on the entity, which generates the ItemDeletedEvent.
            item.Delete();

            // Persist the deletion event.
            await _itemRepository.SaveAsync(item);
        }
    }
}
