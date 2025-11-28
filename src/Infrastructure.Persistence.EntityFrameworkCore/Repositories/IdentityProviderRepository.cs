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

using StorIA.Core.Domain.Entities.Aggregates;
using StorIA.Core.Domain.Interfaces.Repositories;

namespace StorIA.Infrastructure.Persistence.EntityFrameworkCore.Repositories
{
    /// <summary>
    /// Concrete implementation of the repository for <see cref="IdentityProvider"/> entities.
    /// Provides access to identity provider configurations.
    /// </summary>
    public class IdentityProviderRepository : Repository<IdentityProvider>, IIdentityProviderRepository
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="IdentityProviderRepository"/> class.
        /// </summary>
        /// <param name="dbContext">The database context.</param>
        public IdentityProviderRepository(AppDbContext dbContext) : base(dbContext)
        {
        }

        /// <summary>
        /// Asynchronously retrieves all identity providers associated with a specific tenant.
        /// </summary>
        /// <param name="tenantId">The unique identifier of the tenant.</param>
        /// <returns>
        /// A task representing the asynchronous operation. The result contains a collection of <see cref="IdentityProvider"/> entities.
        /// </returns>
        public async Task<IEnumerable<IdentityProvider>> GetByTenantIdAsync(Guid tenantId)
        {
            return await _context.Set<IdentityProvider>()
                .Where(p => p.TenantId == tenantId)
                .ToListAsync();
        }
    }
}
