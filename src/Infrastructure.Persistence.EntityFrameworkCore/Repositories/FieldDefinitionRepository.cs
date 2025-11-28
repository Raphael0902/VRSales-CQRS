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
using System.Linq;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;

using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;

namespace StorIA.Infrastructure.Persistence.EntityFrameworkCore.Repositories
{
    /// <summary>
    /// Concrete implementation of the <see cref="IFieldDefinitionRepository"/> using Entity Framework Core.
    /// Manages the definitions of individual fields within dynamic entity schemas.
    /// </summary>
    public class FieldDefinitionRepository : IFieldDefinitionRepository
    {
        private readonly AppDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="FieldDefinitionRepository"/> class.
        /// </summary>
        /// <param name="context">The database context.</param>
        public FieldDefinitionRepository(AppDbContext context)
        {
            _context = context;
        }

        /// <inheritdoc />
        public async Task<FieldDefinition?> GetByIdAsync(Guid id)
        {
            return await _context.FieldDefinitions.FindAsync(id);
        }

        /// <summary>
        /// Retrieves all field definitions associated with a specific schema.
        /// </summary>
        /// <param name="schemaId">The unique identifier of the entity schema.</param>
        /// <returns>A collection of <see cref="FieldDefinition"/>.</returns>
        public async Task<IEnumerable<FieldDefinition>> GetBySchemaIdAsync(Guid schemaId)
        {
            return await _context.FieldDefinitions
                .Where(fd => fd.EntitySchemaId == schemaId)
                .AsNoTracking()
                .ToListAsync();
        }

        /// <summary>
        /// Retrieves field definitions by their names for a specific schema, useful for batch validation.
        /// </summary>
        /// <param name="schemaId">The unique identifier of the schema.</param>
        /// <param name="names">The list of field names to look up.</param>
        /// <returns>A dictionary mapping field names (case-insensitive) to their definitions.</returns>
        public async Task<Dictionary<string, FieldDefinition>> GetByNamesAsync(Guid schemaId, IEnumerable<string> names)
        {
            // Normalize names to lowercase for consistent lookup
            var lowerCaseNames = names.Select(n => n.ToLowerInvariant()).ToList();

            return await _context.FieldDefinitions
                .Where(fd => fd.EntitySchemaId == schemaId && lowerCaseNames.Contains(fd.Name.ToLowerInvariant()))
                .AsNoTracking()
                .ToDictionaryAsync(fd => fd.Name, StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Adds a new field definition to the context.
        /// </summary>
        /// <param name="fieldDefinition">The field definition to add.</param>
        public async Task AddAsync(FieldDefinition fieldDefinition)
        {
            await _context.FieldDefinitions.AddAsync(fieldDefinition);
        }

        /// <summary>
        /// Deletes a field definition from the context.
        /// </summary>
        /// <param name="fieldDefinition">The field definition to delete.</param>
        /// <remarks>This is an alias for <see cref="Remove"/>.</remarks>
        public void Delete(FieldDefinition fieldDefinition)
        {
            _context.FieldDefinitions.Remove(fieldDefinition);
        }

        /// <summary>
        /// Updates an existing field definition.
        /// </summary>
        /// <param name="fieldDefinition">The field definition to update.</param>
        public void Update(FieldDefinition fieldDefinition)
        {
            _context.FieldDefinitions.Update(fieldDefinition);
        }

        /// <summary>
        /// Removes a field definition from the context.
        /// </summary>
        /// <param name="fieldDefinition">The field definition to remove.</param>
        public void Remove(FieldDefinition fieldDefinition)
        {
            _context.FieldDefinitions.Remove(fieldDefinition);
        }

        /// <summary>
        /// Retrieves a specific field definition by the entity name and field name.
        /// </summary>
        /// <param name="entityName">The name of the entity schema.</param>
        /// <param name="fieldName">The name of the field.</param>
        /// <returns>The <see cref="FieldDefinition"/> if found; otherwise, null.</returns>
        public async Task<FieldDefinition?> GetByEntityAndFieldNameAsync(string entityName, string fieldName)
        {
            return await _context.FieldDefinitions
                .Include(fd => fd.EntitySchema)
                .Where(fd => fd.EntitySchema.Name.ToLower() == entityName.ToLower() && fd.Name.ToLower() == fieldName.ToLower())
                .FirstOrDefaultAsync();
        }
    }
}
