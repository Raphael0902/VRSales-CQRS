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
using StorIA.Core.Domain.Entities;
using StorIA.Core.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;
using StorIA.Infrastructure.Persistence.EntityFrameworkCore;

namespace StorIA.Infrastructure.Persistence.PostgreSql
{
    /// <summary>
    /// Represents the PostgreSQL-specific implementation of the application's database context.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This context inherits from the abstract <see cref="AppDbContext"/> and provides
    /// PostgreSQL-specific configurations, such as mapping JSON columns to <c>jsonb</c>.
    /// </para>
    /// <para>
    /// It is responsible for translating the generic entity model into PostgreSQL relational structures.
    /// </para>
    /// </remarks>
    /// <threadsafety>
    /// <see cref="DbContext"/> is not thread-safe. A separate instance should be used for each
    /// parallel operation or HTTP request scope.
    /// </threadsafety>
    public class PostgreSqlDbContext : AppDbContext
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PostgreSqlDbContext"/> class.
        /// </summary>
        /// <remarks>
        /// This constructor is called by the dependency injection container. It injects the necessary
        /// services to handle user resolution and entity encryption transparency.
        /// </remarks>
        /// <param name="options">
        /// The options to be used by this <see cref="DbContext"/>. Typically configured to use Npgsql.
        /// Must not be null.
        /// </param>
        /// <param name="userResolverService">
        /// Service to resolve the current user's identity and tenant context for auditing and filtering.
        /// Must not be null.
        /// </param>
        /// <param name="encryptableEntityInterceptor">
        /// The interceptor responsible for handling encryption/decryption of entity properties marked
        /// with <see cref="StorIA.Core.Domain.Attributes.EncryptableAttribute"/>. Must not be null.
        /// </param>
        public PostgreSqlDbContext(
            DbContextOptions<PostgreSqlDbContext> options,
            IUserResolverService userResolverService,
            EncryptableEntityInterceptor encryptableEntityInterceptor)
            : base(options, userResolverService, encryptableEntityInterceptor)
        {
        }

        /// <summary>
        /// Configures the model using the model builder.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Overrides the base configuration to apply PostgreSQL-specific mappings.
        /// specifically, it maps the <see cref="AuditLog.Details"/> property to the PostgreSQL <c>jsonb</c> type
        /// for efficient JSON storage and querying.
        /// </para>
        /// </remarks>
        /// <param name="modelBuilder">
        /// The builder being used to construct the model for this context.
        /// </param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // PostgreSQL-specific configuration:
            // Map the 'Details' property of AuditLog to the native 'jsonb' type.
            // This allows for high-performance indexing and querying of the JSON structure within PostgreSQL.
            modelBuilder.Entity<AuditLog>(entity =>
            {
                entity.Property(al => al.Details).HasColumnType("jsonb");
            });
        }
    }
}
