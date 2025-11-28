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
using Microsoft.EntityFrameworkCore;

using StorIA.Core.Application.Common.Interfaces;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;
using StorIA.Infrastructure.Persistence.EntityFrameworkCore;

namespace StorIA.Infrastructure.Persistence.SqlServer
{
    /// <summary>
    /// Represents the concrete Entity Framework Core database context for SQL Server.
    /// Serves as the implementation of the Unit of Work pattern for this provider.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This class inherits from the abstract <see cref="AppDbContext"/> and is responsible for
    /// configuration nuances specific to MS SQL Server (though currently minimal).
    /// </para>
    /// <para>
    /// <strong>Design Note:</strong> It is instantiated via Dependency Injection with specific
    /// <see cref="DbContextOptions{SqlServerDbContext}"/> to ensure that the container resolves
    /// the correct provider options.
    /// </para>
    /// </remarks>
    public class SqlServerDbContext : AppDbContext
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SqlServerDbContext"/> class.
        /// </summary>
        /// <param name="options">
        /// The database context options configuration for SQL Server. Must not be null.
        /// </param>
        /// <param name="userResolverService">
        /// Service to resolve the current user and tenant, used for global query filters and audit.
        /// </param>
        /// <param name="encryptableEntityInterceptor">
        /// Interceptor for handling transparent encryption/decryption of sensitive entity properties.
        /// </param>
        public SqlServerDbContext(
            DbContextOptions<SqlServerDbContext> options,
            IUserResolverService userResolverService,
            EncryptableEntityInterceptor encryptableEntityInterceptor)
            : base(options, userResolverService, encryptableEntityInterceptor)
        {
            // IMPLEMENTATION DETAIL:
            // We pass the dependencies up to the base AppDbContext.
            // The base class handles the actual OnModelCreating and SaveChanges logic.
        }
    }
}
