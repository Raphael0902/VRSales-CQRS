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

using StorIA.Core.Application.Interfaces;
using StorIA.Core.Application.Interfaces.Repositories;
using StorIA.Infrastructure.Persistence.EntityFrameworkCore;
using StorIA.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace StorIA.Infrastructure.Persistence.MySql
{
    /// <summary>
    /// Provides dependency injection extension methods for registering MySQL persistence services.
    /// </summary>
    /// <remarks>
    /// This static class encapsulates the logic for configuring the application to use MySQL
    /// as its backing store. It follows the standard .NET dependency injection pattern.
    /// Note: The actual <see cref="DbContext"/> registration is handled dynamically in the API layer
    /// to support multiple database providers, so this method serves as a hook for any
    /// MySQL-specific repository or service configurations if needed in the future.
    /// </remarks>
    public static class DependencyInjection
    {
        /// <summary>
        /// Registers MySQL-specific persistence services into the dependency injection container.
        /// </summary>
        /// <remarks>
        /// Currently, this method acts as a placeholder or passthrough, as the core <see cref="DbContext"/>
        /// registration logic is centralized. However, it is the designated extension point for
        /// any future MySQL-specific infrastructure requirements.
        /// </remarks>
        /// <param name="services">
        /// The <see cref="IServiceCollection"/> to add services to.
        /// Must not be null.
        /// </param>
        /// <param name="configuration">
        /// The application configuration properties, used to retrieve connection strings
        /// or provider-specific settings. Must not be null.
        /// </param>
        /// <returns>
        /// The same <see cref="IServiceCollection"/> instance so that multiple calls can be chained.
        /// </returns>
        /// <threadsafety>
        /// This method is not thread-safe and is intended to be called during application startup
        /// (composition root), where services are registered sequentially.
        /// </threadsafety>
        public static IServiceCollection AddMySqlPersistence(this IServiceCollection services, IConfiguration configuration)
        {
            // INTERNAL COMMENT:
            // The DbContext is now registered dynamically in the main API project's DatabaseExtensions.
            // This design allows the API to switch providers based on configuration without
            // hard-linking a specific persistence assembly in the startup flow.
            // We keep this method to maintain the standard "Add[Provider]Persistence" pattern
            // and to provide a future hook for MySQL-specific services.
            return services;
        }
    }
}
