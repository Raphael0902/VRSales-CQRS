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
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using StorIA.Infrastructure.Persistence.EntityFrameworkCore;

namespace StorIA.Infrastructure.Persistence.PostgreSql
{
    /// <summary>
    /// Provides extension methods for registering PostgreSQL-specific persistence services into the dependency injection container.
    /// </summary>
    /// <remarks>
    /// This class is responsible for configuring services unique to the PostgreSQL provider.
    /// Note that the primary <see cref="DbContext"/> registration is handled dynamically by the core API infrastructure
    /// to support multi-database toggling. This class serves as a hook for provider-specific add-ons.
    /// </remarks>
    public static class DependencyInjection
    {
        /// <summary>
        /// Registers PostgreSQL-specific persistence services.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Currently, this method acts as a placeholder for future PostgreSQL-specific configurations
        /// (e.g., specialized services, health checks, or metrics) that are not covered by the generic
        /// <see cref="AppDbContext"/> registration.
        /// </para>
        /// <para>
        /// The <see cref="DbContext"/> itself is registered in the API layer using <c>DatabaseExtensions</c>.
        /// </para>
        /// </remarks>
        /// <param name="services">
        /// The <see cref="IServiceCollection"/> to add services to. Must not be null.
        /// </param>
        /// <param name="configuration">
        /// The application <see cref="IConfiguration"/> properties. Must not be null.
        /// </param>
        /// <returns>
        /// The same <see cref="IServiceCollection"/> instance so that multiple calls can be chained.
        /// </returns>
        public static IServiceCollection AddPostgreSqlPersistence(this IServiceCollection services, IConfiguration configuration)
        {
            // The DbContext is now registered dynamically in the main API project's DatabaseExtensions.
            // This method remains to preserve the architectural pattern and allow future extension
            // for PostgreSQL-specific services (e.g., NpgsqlDataSource configuration).
            return services;
        }
    }
}
