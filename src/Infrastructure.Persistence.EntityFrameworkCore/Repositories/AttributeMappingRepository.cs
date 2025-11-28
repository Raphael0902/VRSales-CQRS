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
using StorIA.Infrastructure.Persistence.EntityFrameworkCore;

namespace StorIA.Core.Infrastructure.Persistence.EntityFrameworkCore.Repositories
{
    /// <summary>
    /// Concrete implementation of the <see cref="IAttributeMappingRepository"/>.
    /// Manages the persistence of attribute mappings used to translate IdP claims to user attributes.
    /// </summary>
    public class AttributeMappingRepository : IAttributeMappingRepository
    {
        private readonly AppDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="AttributeMappingRepository"/> class.
        /// </summary>
        /// <param name="context">The database context.</param>
        public AttributeMappingRepository(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Asynchronously retrieves an attribute mapping by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the mapping.</param>
        /// <returns>
        /// A task representing the asynchronous operation. The result contains the <see cref="AttributeMapping"/> if found; otherwise, <c>null</c>.
        /// </returns>
        public async Task<AttributeMapping?> GetByIdAsync(Guid id)
        {
            return await _context.Set<AttributeMapping>().FindAsync(id);
        }

        /// <summary>
        /// Asynchronously retrieves all attribute mappings in the system.
        /// </summary>
        /// <returns>
        /// A task representing the asynchronous operation. The result contains a collection of all <see cref="AttributeMapping"/> entities.
        /// </returns>
        public async Task<IEnumerable<AttributeMapping>> GetAllAsync()
        {
            return await _context.Set<AttributeMapping>().ToListAsync();
        }

        /// <summary>
        /// Asynchronously adds a new attribute mapping to the context.
        /// </summary>
        /// <param name="entity">The mapping entity to add.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task AddAsync(AttributeMapping entity)
        {
            await _context.Set<AttributeMapping>().AddAsync(entity);
        }

        /// <summary>
        /// Updates an existing attribute mapping in the context.
        /// </summary>
        /// <param name="entity">The mapping entity to update.</param>
        public void Update(AttributeMapping entity)
        {
            _context.Set<AttributeMapping>().Update(entity);
        }

        /// <summary>
        /// Removes an attribute mapping from the context.
        /// </summary>
        /// <param name="entity">The mapping entity to remove.</param>
        public void Remove(AttributeMapping entity)
        {
            _context.Set<AttributeMapping>().Remove(entity);
        }

        /// <summary>
        /// Asynchronously retrieves all attribute mappings configured for a specific identity provider.
        /// </summary>
        /// <param name="identityProviderId">The unique identifier of the identity provider.</param>
        /// <returns>
        /// A task representing the asynchronous operation. The result contains a collection of <see cref="AttributeMapping"/> entities.
        /// </returns>
        public async Task<IEnumerable<AttributeMapping>> GetMappingsForProviderAsync(Guid identityProviderId)
        {
            return await _context.Set<AttributeMapping>()
                .Where(m => m.IdentityProviderId == identityProviderId)
                .ToListAsync();
        }
    }
}
