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

using StorIA.Core.Application.DTOs.ReadModels;
using StorIA.Core.Application.Interfaces;

namespace StorIA.Infrastructure.Persistence.EntityFrameworkCore.Repositories
{
    /// <summary>
    /// Repository for accessing Item read models.
    /// </summary>
    public class ItemReadModelRepository : ReadModelRepository<ItemReadModel>, IItemReadModelRepository
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ItemReadModelRepository"/> class.
        /// </summary>
        /// <param name="context">The database context.</param>
        public ItemReadModelRepository(AppDbContext context) : base(context)
        {
        }

        /// <summary>
        /// Checks if an item with the specified SKU already exists for the given tenant.
        /// </summary>
        /// <param name="sku">The SKU to check.</param>
        /// <param name="tenantId">The tenant identifier.</param>
        /// <returns>True if the SKU exists; otherwise, false.</returns>
        /// <remarks>
        /// The check is performed using case-insensitive comparison (OrdinalIgnoreCase).
        /// </remarks>
        public async Task<bool> ExistsBySkuAsync(string sku, Guid tenantId)
        {
            // Using OrdinalIgnoreCase for a case-insensitive, culture-neutral comparison.
            return await _context.ItemReadModels
                .AnyAsync(rm => rm.TenantId == tenantId && rm.Sku.Equals(sku, StringComparison.OrdinalIgnoreCase));
        }
    }
}
