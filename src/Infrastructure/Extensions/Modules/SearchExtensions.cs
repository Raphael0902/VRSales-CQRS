using System;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Nest;

using StorIA.Core.Application.DTOs.Audit;
using StorIA.Core.Application.Interfaces;
using StorIA.Infrastructure.Persistence.Repositories;
using StorIA.Infrastructure.Search.Elasticsearch;

namespace StorIA.Infrastructure.Extensions
{
    /// <summary>
    /// Provides extension methods for registering and configuring search-related services.
    /// </summary>
    /// <remarks>
    /// This class centralizes the dependency injection logic for the application's search and audit
    /// query functionalities. It supports multiple providers (Elasticsearch, Database, or None) and
    /// allows the active provider to be selected via configuration. This modular design ensures that
    /// the core application is decoupled from the specific search technology being used.
    /// </remarks>
    /// <design>
    /// The design follows the "plug-and-play" architectural style of the application. By reading from
    /// <see cref="IConfiguration"/>, it can conditionally register different implementations of
    /// <see cref="ISearchRepository{T}"/> and <see cref="IAuditQueryRepository"/>. It provides safe
    /// fallbacks by using No-Op implementations when a feature is disabled or a provider is not specified,
    /// which enhances application stability and reduces the need for configuration-related checks elsewhere.
    /// </design>
    public static class SearchExtensions
    {
        /// <summary>
        /// Scans the application configuration and registers the appropriate search and audit query services.
        /// </summary>
        /// <remarks>
        /// This method reads the "SearchProvider" section of the configuration to determine which services to register.
        /// - If `SearchProvider:Enabled` is `false`, it registers No-Op implementations for both <see cref="ISearchRepository{T}"/> and <see cref="IAuditQueryRepository"/>.
        /// - If `Enabled` is `true`, it checks the `SearchProvider:Provider` value:
        ///   - "ELASTICSEARCH": It configures and registers Elasticsearch-specific services using <see cref="AddElasticsearchSearch"/>.
        ///   - "DATABASE": It registers a database-backed search repository and a No-Op audit repository as a fallback.
        ///   - "NONE" or other values: It registers the No-Op implementations as a safe default.
        /// </remarks>
        /// <param name="services">The <see cref="IServiceCollection"/> to add the services to.</param>
        /// <param name="config">The application's <see cref="IConfiguration"/> instance.</param>
        /// <returns>The same <see cref="IServiceCollection"/> instance for fluent chaining.</returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown if <paramref name="services"/> or <paramref name="config"/> is null.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// Thrown if the provider is "Elasticsearch" but the `Elasticsearch:Url` configuration is missing.
        /// </exception>
        /// <threadsafety>
        /// This method is not thread-safe and is intended to be called only during the application's single-threaded startup phase.
        /// </threadsafety>
        public static IServiceCollection AddConfiguredSearch(this IServiceCollection services, IConfiguration config)
        {
            if (services == null) throw new ArgumentNullException(nameof(services));
            if (config == null) throw new ArgumentNullException(nameof(config));

            if (!config.GetValue<bool>("SearchProvider:Enabled"))
            {
                // If the entire search module is disabled, use NoOp for everything.
                services.AddScoped(typeof(ISearchRepository<>), typeof(NoOpSearchRepository<>));
                services.AddScoped<IAuditQueryRepository, NoOpAuditQueryRepository>();
                return services;
            }

            // "Database" is a safe default provider if one is not specified.
            string provider = config.GetValue<string>("SearchProvider:Provider") ?? "Database";

            switch (provider.ToUpperInvariant())
            {
                case "ELASTICSEARCH":
                    services.AddElasticsearchSearch(config);
                    break;

                case "DATABASE":
                    services.AddScoped(typeof(ISearchRepository<>), typeof(DatabaseSearchRepository<>));
                    // Register a No-Op audit repository as a fallback when not using Elasticsearch.
                    services.AddScoped<IAuditQueryRepository, NoOpAuditQueryRepository>();
                    break;

                case "NONE":
                default:
                    services.AddScoped(typeof(ISearchRepository<>), typeof(NoOpSearchRepository<>));
                    services.AddScoped<IAuditQueryRepository, NoOpAuditQueryRepository>();
                    break;
            }

            return services;
        }

        /// <summary>
        /// Configures and registers the services required for Elasticsearch.
        /// </summary>
        /// <remarks>
        /// This internal helper method sets up the <see cref="IElasticClient"/> as a singleton. It configures the
        /// client with the URL from the configuration and sets up default index mappings and a template for
        /// audit log events (<see cref="EnrichedAuditEvent"/>). It also registers the Elasticsearch-specific
        /// implementations for <see cref="ISearchRepository{T}"/> and <see cref="IAuditQueryRepository"/>.
        /// </remarks>
        /// <param name="services">The <see cref="IServiceCollection"/> to add the services to.</param>
        /// <param name="config">The application's configuration, used to get the Elasticsearch URL.</param>
        /// <returns>The same <see cref="IServiceCollection"/> for fluent chaining.</returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown if the 'Elasticsearch:Url' configuration is missing or empty.
        /// </exception>
        private static IServiceCollection AddElasticsearchSearch(this IServiceCollection services, IConfiguration config)
        {
            var url = config["Elasticsearch:Url"];
            if (string.IsNullOrEmpty(url))
            {
                throw new InvalidOperationException("SearchProvider is enabled with 'Elasticsearch' but Elasticsearch:Url is not configured.");
            }

            var defaultIndex = "storia-audit-log";

            var settings = new ConnectionSettings(new Uri(url))
                .DefaultIndex(defaultIndex)
                .DefaultMappingFor<EnrichedAuditEvent>(m => m
                    .IndexName($"{defaultIndex}-{DateTime.UtcNow:yyyy.MM}")
                    .IdProperty(p => p.EventId)
                );

            var client = new ElasticClient(settings);

            client.Indices.PutTemplate("storia-audit-log-template", t => t
                .IndexPatterns("storia-audit-log-*")
                .Map<EnrichedAuditEvent>(m => m
                    .AutoMap()
                    .Properties(p => p
                        .Date(d => d.Name(n => n.OccurredOn))
                        .Ip(i => i.Name(n => n.IpAddress))
                        .Keyword(k => k.Name(n => n.EventType))
                    )
                )
            );

            services.AddSingleton<IElasticClient>(client);
            services.AddScoped(typeof(ISearchRepository<>), typeof(ElasticsearchSearchRepository<>));
            services.AddScoped<IAuditQueryRepository, ElasticsearchAuditQueryRepository>();

            return services;
        }
    }
}
