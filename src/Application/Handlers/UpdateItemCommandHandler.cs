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
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

using StorIA.Core.Application.Commands;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;

using DataType = StorIA.Core.Domain.Entities.DataType;

namespace StorIA.Core.Application.Handlers
{
    /// <summary>
    /// Handles the command for updating an existing item, including its dynamic attributes.
    /// </summary>
    /// <remarks>
    /// This command handler orchestrates the update of an `Item` aggregate. It handles both direct
    /// property updates (like the item's name) and updates to dynamic, schema-defined attributes.
    /// It uses an event-sourcing approach, where changes are recorded as domain events within the aggregate
    /// and then persisted.
    /// </remarks>
    /// <threadsafety>
    /// This handler is safe for concurrent execution of different requests. Concurrency control for updates
    /// to the same item aggregate is managed by the aggregate repository, typically using an optimistic
    /// concurrency mechanism (e.g., checking the aggregate version).
    /// </threadsafety>
    public class UpdateItemCommandHandler
    {
        private readonly IAggregateRepository<Item> _itemRepository;
        private readonly IFieldDefinitionRepository _fieldDefRepository;
        private readonly IEntitySchemaRepository _schemaRepository;
        private readonly IUserResolverService _userResolver;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateItemCommandHandler"/> class.
        /// </summary>
        /// <param name="itemRepository">The repository for the Item aggregate.</param>
        /// <param name="fieldDefRepository">The repository for field definitions.</param>
        /// <param name="schemaRepository">The repository for entity schemas.</param>
        /// <param name="userResolver">Service to resolve the current user and tenant.</param>
        public UpdateItemCommandHandler(
            IAggregateRepository<Item> itemRepository,
            IFieldDefinitionRepository fieldDefRepository,
            IEntitySchemaRepository schemaRepository,
            IUserResolverService userResolver)
        {
            _itemRepository = itemRepository;
            _fieldDefRepository = fieldDefRepository;
            _schemaRepository = schemaRepository;
            _userResolver = userResolver;
        }

        /// <summary>
        /// Handles the <see cref="UpdateItemCommand"/>.
        /// </summary>
        /// <param name="command">The command containing the item's ID and updated data.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        /// <exception cref="ValidationException">Thrown if the item is not found or if attribute validation fails.</exception>
        /// <exception cref="InvalidOperationException">Thrown if the 'Item' entity schema is not found.</exception>
        public async Task Handle(UpdateItemCommand command)
        {
            var item = await _itemRepository.GetByIdAsync(command.Id);
            if (item == null)
            {
                throw new ValidationException("Item not found.");
            }

            // 1. Update direct properties of the aggregate.
            // This will generate a domain event within the aggregate.
            item.UpdateName(command.Name);

            // 2. Update dynamic attributes, which also generates domain events.
            if (command.Attributes != null && command.Attributes.Any())
            {
                await UpdateDynamicAttributes(item, command);
            }

            // 3. Persist all generated events in a single transaction.
            await _itemRepository.SaveAsync(item);
        }

        /// <summary>
        /// Updates the dynamic attributes of an item based on the command and the entity schema.
        /// </summary>
        private async Task UpdateDynamicAttributes(Item item, UpdateItemCommand command)
        {
            // The schema is required to validate and interpret the dynamic attributes.
            var itemSchema = await _schemaRepository.GetByNameWithFieldsAsync("Item");
            if (itemSchema == null)
            {
                // FATAL: If the schema for "Item" is missing, the system is in an inconsistent state.
                throw new InvalidOperationException("Entity schema for 'Item' not found.");
            }

            var fieldNames = command.Attributes.Keys;
            var fieldDefinitions = await _fieldDefRepository.GetByNamesAsync(itemSchema.Id, fieldNames);

            foreach (var attribute in command.Attributes)
            {
                if (!fieldDefinitions.TryGetValue(attribute.Key, out var fieldDef))
                {
                    // To maintain data integrity, we reject updates with undefined attributes.
                    throw new ValidationException($"Attribute '{attribute.Key}' is not a valid field for an Item.");
                }

                var fieldValue = item.FieldValues.FirstOrDefault(fv => fv.FieldDefinitionId == fieldDef.Id);
                if (fieldValue == null)
                {
                    // NOTE: This implementation focuses on updating existing attributes.
                    // Adding a new attribute would require a different domain event (e.g., FieldValueAdded).
                    // For now, we skip attributes that don't already have a value.
                    continue;
                }

                // Perform domain-level validation before applying the change.
                ValidateFieldValue(fieldDef, attribute.Value);

                // This method call on the aggregate will generate a `FieldValueUpdatedEvent`.
                item.UpdateFieldValue(fieldValue, fieldDef, attribute.Value);
            }
        }

        /// <summary>
        /// Validates a value against its field definition.
        /// </summary>
        private void ValidateFieldValue(FieldDefinition fieldDef, object value)
        {
            var valueStr = value?.ToString();

            if (fieldDef.IsRequired && string.IsNullOrWhiteSpace(valueStr))
            {
                throw new ValidationException($"Field '{fieldDef.Name}' is required.");
            }

            // Basic type validation.
            switch (fieldDef.Type)
            {
                case DataType.Number:
                    if (!string.IsNullOrWhiteSpace(valueStr) && !decimal.TryParse(valueStr, out _))
                        throw new ValidationException($"Field '{fieldDef.Name}' must be a valid number.");
                    break;
                case DataType.DateTime:
                    if (!string.IsNullOrWhiteSpace(valueStr) && !DateTime.TryParse(valueStr, out _))
                        throw new ValidationException($"Field '{fieldDef.Name}' must be a valid date.");
                    break;
            }

            // Regular expression validation.
            if (!string.IsNullOrEmpty(fieldDef.ValidationRegex) && !string.IsNullOrEmpty(valueStr))
            {
                if (!Regex.IsMatch(valueStr, fieldDef.ValidationRegex))
                {
                    throw new ValidationException($"Value for '{fieldDef.Name}' does not match the required format.");
                }
            }
        }
    }
}
