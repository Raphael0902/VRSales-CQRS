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

using AutoMapper;

using Microsoft.EntityFrameworkCore;

using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Application.Services
{
    /// <summary>
    /// Implements the service for managing field definitions.
    /// </summary>
    public class FieldDefinitionService : IFieldDefinitionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IUserResolverService _userResolverService;

        public FieldDefinitionService(IUnitOfWork unitOfWork, IMapper mapper, IUserResolverService userResolverService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userResolverService = userResolverService;
        }

        public async Task<FieldDefinitionDto> CreateFieldDefinitionAsync(CreateFieldDefinitionRequestDto request)
        {
            // Validate that the referenced EntitySchema exists.
            var schemaExists = await _unitOfWork.EntitySchemas.GetByIdAsync(request.EntitySchemaId);
            if (schemaExists == null)
            {
                throw new ValidationException("The specified EntitySchemaId does not exist.");
            }

            var fieldDefinition = _mapper.Map<FieldDefinition>(request);

            // Manually set TenantId
            var tenantId = _userResolverService.GetTenantId();
            typeof(FieldDefinition).GetProperty(nameof(FieldDefinition.TenantId))?.SetValue(fieldDefinition, tenantId);

            await _unitOfWork.FieldDefinitions.AddAsync(fieldDefinition);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<FieldDefinitionDto>(fieldDefinition);
        }

        public async Task<FieldDefinitionDto> GetFieldDefinitionByIdAsync(Guid id)
        {
            var fieldDefinition = await _unitOfWork.FieldDefinitions.GetByIdAsync(id);
            return _mapper.Map<FieldDefinitionDto>(fieldDefinition);
        }

        public async Task<IEnumerable<FieldDefinitionDto>> GetFieldDefinitionsBySchemaAsync(Guid schemaId)
        {
            var fieldDefinitions = await _unitOfWork.FieldDefinitions.GetBySchemaIdAsync(schemaId);
            return _mapper.Map<IEnumerable<FieldDefinitionDto>>(fieldDefinitions);
        }

        public async Task<bool> DeleteFieldDefinitionAsync(Guid id)
        {
            var fieldDefinition = await _unitOfWork.FieldDefinitions.GetByIdAsync(id);
            if (fieldDefinition == null)
            {
                return false;
            }

            // Check if any FieldValue is using this definition.
            var isFieldInUse = await _unitOfWork.FieldValues.IsFieldDefinitionInUse(id);
            if (isFieldInUse)
            {
                throw new ValidationException("This field definition cannot be deleted because it is in use by at least one item.");
            }

            try
            {
                _unitOfWork.FieldDefinitions.Delete(fieldDefinition);
                await _unitOfWork.CompleteAsync();
                return true;
            }
            catch (DbUpdateException ex)
            {
                // Fallback for race conditions or other integrity issues.
                throw new InvalidOperationException("An error occurred while deleting the field definition. It might still be in use.", ex);
            }
        }
    }
}
