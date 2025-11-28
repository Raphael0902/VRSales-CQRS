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
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

using AutoMapper;

using Microsoft.EntityFrameworkCore;

using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;

using DataType = StorIA.Core.Domain.Entities.DataType;

namespace StorIA.Core.Application.Services
{
    /// <summary>
    /// Implements the service for managing items.
    /// </summary>
    public class ItemService : IItemService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IUserResolverService _userResolverService;

        public ItemService(IUnitOfWork unitOfWork, IMapper mapper, IUserResolverService userResolverService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userResolverService = userResolverService;
        }

        public async Task<ItemDto> CreateItemAsync(CreateItemRequestDto request)
        {
            if (await _unitOfWork.Items.GetBySkuAsync(request.Sku) != null)
            {
                throw new ValidationException("An item with this SKU already exists.");
            }

            var newItem = _mapper.Map<Item>(request);
            var tenantId = _userResolverService.GetTenantId();
            typeof(Item).GetProperty(nameof(Item.TenantId))?.SetValue(newItem, tenantId);

            await ProcessAttributes(newItem, request.Attributes);

            await _unitOfWork.Items.AddAsync(newItem);
            await _unitOfWork.CompleteAsync();

            var createdItem = await _unitOfWork.Items.GetByIdAsync(newItem.Id);
            return _mapper.Map<ItemDto>(createdItem);
        }

        public async Task<ItemDto> GetItemByIdAsync(Guid id)
        {
            var item = await _unitOfWork.Items.GetByIdAsync(id);
            return _mapper.Map<ItemDto>(item);
        }

        public async Task<PagedResult<ItemDto>> GetAllItemsAsync(QueryParameters queryParams)
        {
            var pagedItems = await _unitOfWork.Items.GetPagedAsync(queryParams);
            var itemsDto = _mapper.Map<IEnumerable<ItemDto>>(pagedItems.Items);

            return new PagedResult<ItemDto>(
                itemsDto,
                pagedItems.TotalCount,
                pagedItems.PageNumber,
                pagedItems.PageSize
            );
        }

        public async Task<bool> UpdateItemAsync(Guid id, UpdateItemRequestDto request)
        {
            // Fetch the item with tracking and included FieldValues in a single, efficient call.
            var itemToUpdate = await _unitOfWork.Items.GetByIdWithDetailsForUpdateAsync(id);
            if (itemToUpdate == null) return false;

            // Map the simple properties from the request (e.g., Name) to the entity.
            _mapper.Map(request, itemToUpdate);

            // Process the dynamic attributes, handling creates, updates, and deletes.
            await ProcessAttributes(itemToUpdate, request.Attributes);

            // The UnitOfWork will commit all tracked changes.
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> DeleteItemAsync(Guid id)
        {
            var item = await _unitOfWork.Items.GetByIdAsync(id);
            if (item == null) return false;

            try
            {
                await _unitOfWork.Items.DeleteAsync(id);
                await _unitOfWork.CompleteAsync();
                return true;
            }
            catch (DbUpdateException)
            {
                throw new ValidationException("This item cannot be deleted because it has a movement history.");
            }
        }

        private async Task ProcessAttributes(Item item, Dictionary<string, object> attributes)
        {
            var itemSchema = await _unitOfWork.EntitySchemas.GetByNameWithFieldsAsync("Item");
            if (itemSchema == null) throw new InvalidOperationException("Item schema is not configured.");

            // On creation, check for required fields that are missing.
            if (item.Id == Guid.Empty) // Heuristic for creation
            {
                foreach (var fieldDef in itemSchema.FieldDefinitions.Where(fd => fd.IsRequired))
                {
                    if (!attributes.ContainsKey(fieldDef.Name) || attributes[fieldDef.Name] == null)
                    {
                        throw new ValidationException($"Attribute '{fieldDef.Name}' is required.");
                    }
                }
            }

            // Process the attributes provided in the request.
            foreach (var attribute in attributes)
            {
                var fieldDef = itemSchema.FieldDefinitions.FirstOrDefault(fd => fd.Name.Equals(attribute.Key, StringComparison.OrdinalIgnoreCase));
                if (fieldDef == null)
                {
                    throw new ValidationException($"Attribute '{attribute.Key}' is not a defined field for an Item.");
                }

                // Validate type and regex
                var stringValue = attribute.Value?.ToString();
                if (!string.IsNullOrEmpty(stringValue))
                {
                    // Type validation
                    bool isValidType = fieldDef.Type switch
                    {
                        DataType.Number => decimal.TryParse(stringValue, NumberStyles.Any, CultureInfo.InvariantCulture, out _),
                        DataType.DateTime => DateTime.TryParse(stringValue, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal, out _),
                        DataType.Boolean => bool.TryParse(stringValue, out _),
                        DataType.String => true, // Text is always a valid string type
                        _ => false,
                    };

                    if (!isValidType)
                    {
                        throw new ValidationException($"Attribute '{attribute.Key}' has an invalid value for type '{fieldDef.Type}'.");
                    }

                    // Regex validation
                    if (!string.IsNullOrEmpty(fieldDef.ValidationRegex))
                    {
                        if (!Regex.IsMatch(stringValue, fieldDef.ValidationRegex, RegexOptions.None, TimeSpan.FromMilliseconds(100)))
                        {
                            throw new ValidationException($"Attribute '{attribute.Key}' does not match the required format.");
                        }
                    }
                }

                var existingValue = item.FieldValues.FirstOrDefault(fv => fv.FieldDefinitionId == fieldDef.Id);

                // If the incoming value is null/empty, remove the existing attribute.
                if (string.IsNullOrEmpty(stringValue))
                {
                    if (existingValue != null)
                    {
                        item.FieldValues.Remove(existingValue);
                    }
                }
                else // If there is a value, add or update the attribute.
                {
                    if (existingValue != null)
                    {
                        // Because FieldValue is immutable, we replace it.
                        item.FieldValues.Remove(existingValue);
                        item.FieldValues.Add(new FieldValue(fieldDef.Id, item.Id, stringValue));
                    }
                    else
                    {
                        item.FieldValues.Add(new FieldValue(fieldDef.Id, item.Id, stringValue));
                    }
                }
            }
        }
    }
}
