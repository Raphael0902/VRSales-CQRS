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
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;

using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.ReadModels;

namespace StorIA.Infrastructure.Persistence.EntityFrameworkCore.Repositories
{
    /// <summary>
    /// Repository for accessing user read models.
    /// Extends the generic <see cref="ReadModelRepository{UserReadModel}"/> with specific query capabilities.
    /// </summary>
    public class UserReadModelRepository : ReadModelRepository<UserReadModel>, IUserReadModelRepository
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UserReadModelRepository"/> class.
        /// </summary>
        /// <param name="context">The database context.</param>
        public UserReadModelRepository(AppDbContext context) : base(context)
        {
        }

        /// <summary>
        /// Asynchronously retrieves a user read model by its email address.
        /// </summary>
        /// <param name="email">The email address of the user.</param>
        /// <returns>
        /// A task representing the asynchronous operation. The result contains the <see cref="UserReadModel"/> if found; otherwise, <c>null</c>.
        /// </returns>
        /// <performance>
        /// Uses <c>AsNoTracking()</c> for optimal read performance.
        /// </performance>
        public async Task<UserReadModel?> GetByEmailAsync(string email)
        {
            return await _context.UserReadModels
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == email);
        }
    }
}
