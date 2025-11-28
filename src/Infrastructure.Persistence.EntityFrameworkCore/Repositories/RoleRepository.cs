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

using Microsoft.EntityFrameworkCore;

using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;

namespace StorIA.Infrastructure.Persistence.EntityFrameworkCore.Repositories
{
    /// <summary>
    /// Concrete implementation of the <see cref="IRoleRepository"/> using Entity Framework Core.
    /// Manages the persistence of <see cref="Role"/> entities and their relationships.
    /// </summary>
    public class RoleRepository : IRoleRepository
    {
        private readonly AppDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="RoleRepository"/> class.
        /// </summary>
        /// <param name="context">The database context.</param>
        public RoleRepository(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Asynchronously retrieves a role by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the role.</param>
        /// <returns>
        /// A task representing the asynchronous operation. The result contains the <see cref="Role"/> if found; otherwise, <c>null</c>.
        /// </returns>
        public async Task<Role?> GetByIdAsync(Guid id)
        {
            return await _context.Roles.FindAsync(id);
        }

        /// <summary>
        /// Asynchronously retrieves all roles, including their associated permissions.
        /// </summary>
        /// <returns>
        /// A task representing the asynchronous operation. The result contains a collection of <see cref="Role"/> entities.
        /// </returns>
        /// <performance>
        /// This method uses <c>AsNoTracking()</c> to improve read performance, as the results are not expected to be modified immediately in this context.
        /// </performance>
        public async Task<IEnumerable<Role>> GetAllAsync()
        {
            return await _context.Roles
                .Include(r => r.Permissions)
                .ThenInclude(rp => rp.Permission)
                .AsNoTracking()
                .ToListAsync();
        }

        /// <summary>
        /// Asynchronously adds a new role to the context.
        /// </summary>
        /// <param name="role">The role entity to add.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task AddAsync(Role role)
        {
            await _context.Roles.AddAsync(role);
        }

        /// <summary>
        /// Asynchronously retrieves a role by its ID, eagerly loading its permissions.
        /// </summary>
        /// <param name="roleId">The unique identifier of the role.</param>
        /// <returns>
        /// A task representing the asynchronous operation. The result contains the <see cref="Role"/> with its permissions if found; otherwise, <c>null</c>.
        /// </returns>
        public async Task<Role?> GetByIdWithPermissionsAsync(Guid roleId)
        {
            return await _context.Roles
               .Include(r => r.Permissions)
               .FirstOrDefaultAsync(r => r.Id == roleId);
        }
    }
}
