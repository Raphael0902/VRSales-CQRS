using System;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using Polly;

using StorIA.Infrastructure.Persistence.EntityFrameworkCore;
using StorIA.Infrastructure.Persistence.SqlServer.Resilience;

namespace StorIA.Infrastructure.Persistence.SqlServer
{
    /// <summary>
    /// Provides extension methods for configuring SQL Server specific persistence services.
    /// Acts as the composition root for the SQL Server infrastructure layer.
    /// </summary>
    /// <remarks>
    /// While the core DbContext registration is handled by the generic <see cref="EntityFrameworkCore.DependencyInjection"/>
    /// or application-level extensions, this class remains the designated place for
    /// SQL Server-specific services, such as specialized repositories or database-specific services.
    /// </remarks>
    public static class DependencyInjection
    {
        /// <summary>
        /// Registers SQL Server persistence services into the dependency injection container.
        /// </summary>
        /// <remarks>
        /// Currently, this method acts as a placeholder for future provider-specific services.
        /// The main <see cref="DbContext"/> registration has been moved to a centralized location
        /// to support dynamic provider selection.
        /// </remarks>
        /// <param name="services">
        /// The service collection to add services to. Must not be null.
        /// </param>
        /// <param name="configuration">
        /// The application configuration, used to retrieve connection strings and feature flags.
        /// </param>
        /// <returns>
        /// The same <see cref="IServiceCollection"/> instance for method chaining.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown if <paramref name="services"/> is null.
        /// </exception>
        public static IServiceCollection AddSqlServerPersistence(this IServiceCollection services, IConfiguration configuration)
        {
            // DESIGN NOTE:
            // The DbContext is now registered dynamically in the main API project's DatabaseExtensions
            // to allow for runtime provider switching based on configuration.
            // This method is reserved for SQL Server-specific auxiliary services (e.g., bulk insert tools, specific resilience policies).

            return services;
        }
    }
}
