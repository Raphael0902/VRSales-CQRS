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

namespace StorIA.Infrastructure.Persistence.MySql
{
    /// <summary>
    /// Represents the concrete Entity Framework Core database context for MySQL.
    /// </summary>
    /// <remarks>
    /// This class extends the abstract <see cref="AppDbContext"/> to provide a MySQL-specific implementation.
    /// It inherits all entity configurations (DbSets) and core logic (SaveChanges overrides, domain event dispatching)
    /// from the base class.
    /// <para>
    /// This context is registered as the scoped implementation of <see cref="AppDbContext"/>
    /// when the MySQL provider is selected in the application configuration.
    /// </para>
    /// </remarks>
    /// <threadsafety>
    /// Like the base <see cref="DbContext"/>, this class is not thread-safe.
    /// Instance members are not guaranteed to be thread safe.
    /// </threadsafety>
    public class MySqlDbContext : AppDbContext
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MySqlDbContext"/> class.
        /// </summary>
        /// <remarks>
        /// This constructor is called by the dependency injection container. It propagates dependencies
        /// to the base <see cref="AppDbContext"/> to initialize the shared infrastructure features
        /// like tenant resolution and encryption interception.
        /// </remarks>
        /// <param name="options">
        /// The options to be used by a <see cref="DbContext"/>.
        /// Should contain the configuration for the MySQL provider (connection string, server version).
        /// Must not be null.
        /// </param>
        /// <param name="userResolverService">
        /// The service used to resolve the current user's identity and tenant context.
        /// This is essential for applying Global Query Filters for multi-tenancy.
        /// Must not be null.
        /// </param>
        /// <param name="encryptableEntityInterceptor">
        /// The interceptor responsible for handling automatic encryption and decryption of
        /// properties marked with <see cref="StorIA.Core.Domain.Attributes.EncryptableAttribute"/>.
        /// Must not be null.
        /// </param>
        /// <exception cref="System.ArgumentNullException">
        /// Thrown if any of the required dependencies are null.
        /// </exception>
        public MySqlDbContext(
            DbContextOptions<MySqlDbContext> options,
            IUserResolverService userResolverService,
            EncryptableEntityInterceptor encryptableEntityInterceptor)
            : base(options, userResolverService, encryptableEntityInterceptor)
        {
            // INTERNAL COMMENT:
            // We pass the dependencies up to the base AppDbContext.
            // The logic for resolving the concrete DbContext type in DI
            // (e.g., services.AddScoped<AppDbContext>(p => p.GetRequiredService<MySqlDbContext>()))
            // ensures that this constructor is used when the abstract base is requested.
        }
    }
}
