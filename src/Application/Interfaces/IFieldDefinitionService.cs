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
using System.Collections.Generic;
using System.Threading.Tasks;

using StorIA.Core.Application.DTOs;

namespace StorIA.Core.Application.Interfaces
{
    /// <summary>
    /// Defines the contract for a service that manages field definitions.
    /// </summary>
    public interface IFieldDefinitionService
    {
        /// <summary>
        /// Creates a new field definition.
        /// </summary>
        /// <param name="request">The DTO containing the data for the new field definition.</param>
        /// <returns>A DTO representing the newly created field definition.</returns>
        Task<FieldDefinitionDto> CreateFieldDefinitionAsync(CreateFieldDefinitionRequestDto request);

        /// <summary>
        /// Retrieves a field definition by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the field definition.</param>
        /// <returns>A DTO representing the found field definition, or null if not found.</returns>
        Task<FieldDefinitionDto> GetFieldDefinitionByIdAsync(Guid id);

        /// <summary>
        /// Retrieves all field definitions for a given entity schema.
        /// </summary>
        /// <param name="schemaId">The unique identifier of the entity schema.</param>
        /// <returns>A list of DTOs representing the field definitions.</returns>
        Task<IEnumerable<FieldDefinitionDto>> GetFieldDefinitionsBySchemaAsync(Guid schemaId);

        /// <summary>
        /// Deletes a field definition.
        /// </summary>
        /// <param name="id">The unique identifier of the field definition to delete.</param>
        /// <returns>True if the deletion was successful, false if not found.</returns>
        Task<bool> DeleteFieldDefinitionAsync(Guid id);
    }
}
