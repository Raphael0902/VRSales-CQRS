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
using StorIA.Core.Domain.Entities.Aggregates;

namespace StorIA.Infrastructure.Persistence.EntityFrameworkCore.Repositories
{
    /// <summary>
    /// Concrete implementation of the <see cref="IPolicyRepository"/>.
    /// Manages the persistence of ABAC policies.
    /// </summary>
    public class PolicyRepository : Repository<Policy>, IPolicyRepository
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PolicyRepository"/> class.
        /// </summary>
        /// <param name="context">The database context.</param>
        public PolicyRepository(AppDbContext context) : base(context)
        {
        }

        /// <summary>
        /// Asynchronously retrieves all policies associated with a specific tenant.
        /// </summary>
        /// <param name="tenantId">The unique identifier of the tenant.</param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains a collection
        /// of policies for the specified tenant.
        /// </returns>
        public async Task<IEnumerable<Policy>> ListByTenantAsync(Guid tenantId)
        {
            return await _context.Policies
                .Where(p => p.TenantId == tenantId)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        /// <summary>
        /// Asynchronously retrieves the single active policy for a given name and tenant.
        /// </summary>
        /// <param name="tenantId">The unique identifier of the tenant.</param>
        /// <param name="name">The name of the policy.</param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains the active
        /// policy, or null if no active policy with that name is found.
        /// </returns>
        public async Task<Policy?> GetActivePolicyByNameAsync(Guid tenantId, string name)
        {
            return await _context.Policies
                .SingleOrDefaultAsync(p => p.TenantId == tenantId && p.Name == name && p.IsActive);
        }
    }
}
