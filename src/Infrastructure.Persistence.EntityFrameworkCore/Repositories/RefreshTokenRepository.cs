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
using StorIA.Core.Domain.Entities;

namespace StorIA.Infrastructure.Persistence.EntityFrameworkCore.Repositories
{
    /// <summary>
    /// Concrete implementation of the <see cref="IRefreshTokenRepository"/> using Entity Framework Core.
    /// Manages the secure storage and retrieval of refresh tokens for authentication.
    /// </summary>
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly AppDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="RefreshTokenRepository"/> class.
        /// </summary>
        /// <param name="context">The database context to be used for data operations.</param>
        public RefreshTokenRepository(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Asynchronously retrieves a refresh token by its string value.
        /// </summary>
        /// <param name="token">The refresh token string to search for.</param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains the 
        /// <see cref="RefreshToken"/> entity if found; otherwise, null.
        /// </returns>
        /// <remarks>
        /// This method performs eager loading of the related <see cref="User"/> entity using <c>.Include()</c>.
        /// This ensures that the user context is immediately available for validating the token and generating new JWTs,
        /// avoiding the N+1 query problem.
        /// </remarks>
        public async Task<RefreshToken?> GetByTokenAsync(string token)
        {
            // The .Include() method is used to load the related User data in the same query (Eager Loading).
            // This is crucial for the AuthService to generate a new JWT without requiring additional database queries.
            return await _context.RefreshTokens
                .Include(rt => rt.User)
                .FirstOrDefaultAsync(rt => rt.Token == token);
        }

        /// <summary>
        /// Asynchronously adds a new refresh token to the database context.
        /// </summary>
        /// <param name="token">The <see cref="RefreshToken"/> entity to add.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        /// <remarks>
        /// Note: This method only adds the entity to the tracked context.
        /// A call to <c>SaveChangesAsync()</c> (via the Unit of Work) is required to permanently persist the data.
        /// </remarks>
        public async Task AddAsync(RefreshToken token)
        {
            await _context.RefreshTokens.AddAsync(token);
        }
    }
}
