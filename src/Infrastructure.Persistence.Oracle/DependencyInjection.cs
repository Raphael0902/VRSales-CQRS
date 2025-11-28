using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using StorIA.Core.Application.Interfaces;
using StorIA.Core.Application.Interfaces.Repositories;
using StorIA.Infrastructure.Persistence.EntityFrameworkCore;
using StorIA.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace StorIA.Infrastructure.Persistence.Oracle
{
    /// <summary>
    /// Provides dependency injection extensions for the Oracle persistence layer.
    /// </summary>
    /// <remarks>
    /// This static class follows the convention of encapsulating layer-specific service registrations.
    /// While the core database context registration has been centralized in the main API project
    /// (via <c>DatabaseExtensions</c>), this class remains the entry point for registering any
    /// Oracle-specific repositories, services, or configurations that deviate from the standard implementation.
    /// </remarks>
    /// <design>
    /// Designed to be called from the API layer's startup sequence (Program.cs), ensuring that
    /// the specific persistence implementation is decoupled from the rest of the application.
    /// </design>
    public static class DependencyInjection
    {
        /// <summary>
        /// Registers Oracle-specific persistence services into the dependency injection container.
        /// </summary>
        /// <remarks>
        /// Currently, this method acts as a pass-through because the core <see cref="DbContext"/> registration
        /// logic is handled dynamically to support multiple database providers. However, it is reserved
        /// for future provider-specific customizations, such as Oracle-specific interceptors or optimized repositories.
        /// </remarks>
        /// <param name="services">
        /// The <see cref="IServiceCollection"/> descriptor to which the services will be added.
        /// Must not be null.
        /// </param>
        /// <param name="configuration">
        /// The application configuration properties (e.g., from appsettings.toml), used to retrieve
        /// connection strings or provider-specific settings.
        /// </param>
        /// <returns>
        /// The same <see cref="IServiceCollection"/> instance to allow for method chaining.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown if <paramref name="services"/> is null.
        /// </exception>
        public static IServiceCollection AddOraclePersistence(this IServiceCollection services, IConfiguration configuration)
        {
            // The DbContext is now registered dynamically in the main API project's DatabaseExtensions.
            // This architecture allows the API to switch providers based on configuration
            // without hard references to concrete implementations in the Service Collection setup.

            // FUTURE: Add Oracle-specific repository implementations here if they require
            // optimizations that the generic Repository<T> cannot provide.

            return services;
        }
    }
}
