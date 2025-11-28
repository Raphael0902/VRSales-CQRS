using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StorIA.Core.Application.Interfaces;
using StorIA.Infrastructure.Services;
using System;

namespace StorIA.Infrastructure.Extensions
{
    /// <summary>
    /// Provides extension methods for registering and configuring the event archiver module.
    /// </summary>
    /// <remarks>
    /// This static class follows the modular pattern used in the application, allowing the event archiver
    /// to be conditionally registered based on configuration settings. It supports multiple providers
    /// and ensures a fallback to a default implementation if the configuration is incomplete.
    /// </remarks>
    /// <design>
    /// The design allows for a "plug-and-play" architecture. The application can run without a
    /// configured event archiver, falling back to a local file system archiver. This decouples the
    /// core application logic from the specific implementation details of event archiving. It avoids
    /// runtime failures due to missing configuration for optional modules.
    /// </design>
    public static class ArchiverExtensions
    {
        /// <summary>
        /// Scans the application configuration and registers the appropriate event archiver service.
        /// </summary>
        /// <remarks>
        /// This method reads the "EventArchiver" section of the configuration.
        /// - If `EventArchiver:Enabled` is `false`, it registers the default file-system archiver as a safe fallback.
        /// - If `Enabled` is `true`, it checks the `EventArchiver:Provider` key.
        /// - If the provider is "AzureStorage", it attempts to register the <see cref="AzureBlobEventArchiver"/> using the "AzureStorage" connection string.
        /// - If the connection string is missing, it falls back to the <see cref="FileBlobEventArchiver"/>.
        /// - For any other provider or if the provider is not specified, it defaults to the <see cref="FileBlobEventArchiver"/>.
        /// </remarks>
        /// <param name="services">The <see cref="IServiceCollection"/> to add the services to.</param>
        /// <param name="config">The application's <see cref="IConfiguration"/> instance.</param>
        /// <returns>The same <see cref="IServiceCollection"/> instance, allowing for fluent chaining.</returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown if <paramref name="services"/> or <paramref name="config"/> is null.
        /// </exception>
        /// <threadsafety>
        /// This method is not thread-safe and should only be called during the application's startup and configuration phase, which is single-threaded.
        /// </threadsafety>
        /// <performance>
        /// This method involves configuration access and reflection for service registration.
        /// Its performance impact is negligible as it is only called once at application startup.
        /// </performance>
        public static IServiceCollection AddConfigurableArchiver(this IServiceCollection services, IConfiguration config)
        {
            if (services == null) throw new ArgumentNullException(nameof(services));
            if (config == null) throw new ArgumentNullException(nameof(config));

            var archiverEnabled = config.GetValue<bool>("EventArchiver:Enabled");
            if (!archiverEnabled)
            {
                // Register a null/noop archiver if you want to completely disable it
                // Or register the file system archiver as a default fallback.
                services.AddSingleton<StorIA.Core.Application.Interfaces.IEventArchiver, StorIA.Infrastructure.Services.FileBlobEventArchiver>();
                return services;
            }

            var archiverProvider = config.GetValue<string>("EventArchiver:Provider");
            if (archiverProvider != null && archiverProvider.Equals("AzureStorage", System.StringComparison.OrdinalIgnoreCase))
            {
                var connectionString = config.GetConnectionString("AzureStorage");
                if (!string.IsNullOrEmpty(connectionString))
                {
                    services.AddSingleton<StorIA.Core.Application.Interfaces.IEventArchiver>(new StorIA.Infrastructure.Services.AzureBlobEventArchiver(connectionString));
                }
                else
                {
                    // Fallback to file archiver if Azure connection string is missing
                    services.AddSingleton<StorIA.Core.Application.Interfaces.IEventArchiver, StorIA.Infrastructure.Services.FileBlobEventArchiver>();
                }
            }
            else
            {
                // Default to file system archiver
                services.AddSingleton<StorIA.Core.Application.Interfaces.IEventArchiver, StorIA.Infrastructure.Services.FileBlobEventArchiver>();
            }

            return services;
        }
    }
}
