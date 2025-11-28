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
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;

using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;

namespace StorIA.Infrastructure.Persistence.EntityFrameworkCore.Repositories
{
    /// <summary>
    /// Concrete implementation of the <see cref="IEntitySchemaRepository"/> using Entity Framework Core.
    /// Manages the definition of dynamic entity schemas.
    /// </summary>
    public class EntitySchemaRepository : IEntitySchemaRepository
    {
        private readonly AppDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="EntitySchemaRepository"/> class.
        /// </summary>
        /// <param name="context">The database context.</param>
        public EntitySchemaRepository(AppDbContext context)
        {
            _context = context;
        }

        /// <inheritdoc />
        /// <remarks>
        /// Eagerly loads <see cref="EntitySchema.FieldDefinitions"/> to provide a complete schema definition.
        /// </remarks>
        public async Task<EntitySchema?> GetByNameWithFieldsAsync(string name)
        {
            return await _context.EntitySchemas
                .Include(es => es.FieldDefinitions)
                .AsNoTracking()
                .FirstOrDefaultAsync(es => es.Name.ToLower() == name.ToLower());
        }

        /// <inheritdoc />
        public async Task<EntitySchema?> GetByIdAsync(Guid id)
        {
            return await _context.EntitySchemas.FindAsync(id);
        }

        /// <summary>
        /// Retrieves an entity schema by its name.
        /// </summary>
        /// <param name="name">The name of the schema.</param>
        /// <returns>A task returning the <see cref="EntitySchema"/> if found.</returns>
        public async Task<EntitySchema?> GetByNameAsync(string name)
        {
            return await _context.EntitySchemas
                .FirstOrDefaultAsync(es => es.Name.ToLower() == name.ToLower());
        }

        /// <summary>
        /// Adds a new entity schema to the context.
        /// </summary>
        /// <param name="schema">The schema to add.</param>
        /// <returns>A task representing the operation.</returns>
        public async Task AddAsync(EntitySchema schema)
        {
            await _context.EntitySchemas.AddAsync(schema);
        }
    }
}
