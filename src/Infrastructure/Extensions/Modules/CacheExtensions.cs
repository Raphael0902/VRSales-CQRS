using System;
using System.Collections.Generic; // <--- Adicionado
using System.Threading.Tasks;    // <--- Adicionado

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using StackExchange.Redis;

using StorIA.Core.Application.Common.Interfaces;
using StorIA.Core.Application.Interfaces; // Namespace para IReadFrequencyTracker
using StorIA.Infrastructure.Cache.InMemory;
using StorIA.Infrastructure.Cache.NoOp;
using StorIA.Infrastructure.Cache.Redis;
using StorIA.Infrastructure.Services;     // Namespace para ReadFrequencyTracker (real)

namespace StorIA.Infrastructure.Extensions
{
    /// <summary>
    /// Implements the <see cref="IReadFrequencyTracker"/> interface with a "No-Operation" strategy.
    /// </summary>
    /// <remarks>
    /// This class is a key part of the Null Object Pattern. It provides a default, inert implementation
    /// that can be registered in the dependency injection container when the caching or read-tracking
    /// features are disabled. This prevents the need for null checks in the application logic.
    /// Its methods are designed to be safe, fast, and have no side effects.
    /// </remarks>
    /// <threadsafety>
    /// Instances of this class are inherently thread-safe as they are stateless.
    /// </threadsafety>
    public class NoOpReadFrequencyTracker : IReadFrequencyTracker
    {
        /// <summary>
        /// A No-Op implementation that completes immediately without performing any action.
        /// </summary>
        /// <param name="aggregateId">The ID of the aggregate, which is ignored by this implementation.</param>
        /// <returns>A <see cref="Task"/> that is already successfully completed.</returns>
        /// <performance>
        /// O(1) complexity. Returns a cached, completed Task, resulting in zero allocation.
        /// </performance>
        public Task TrackReadAsync(Guid aggregateId)
        {
            return Task.CompletedTask;
        }

        /// <summary>
        /// A No-Op implementation that returns an empty dictionary.
        /// </summary>
        /// <param name="aggregateIds">A collection of aggregate IDs, which is ignored by this implementation.</param>
        /// <returns>
        /// A <see cref="Task{TResult}"/> that is already completed with an empty <see cref="Dictionary{Guid, Int32}"/>.
        /// This method never returns null.
        /// </returns>
        /// <performance>
        /// O(1) complexity. Returns a new but empty dictionary.
        /// </performance>
        public Task<Dictionary<Guid, int>> GetReadFrequenciesAsync(IEnumerable<Guid> aggregateIds)
        {
            return Task.FromResult(new Dictionary<Guid, int>());
        }
    }

    /// <summary>
    /// Provides extension methods for registering and configuring caching services.
    /// </summary>
    /// <remarks>
    /// This class enables a modular approach to caching. It allows the application to select a cache
    /// provider (like Redis or InMemory) or to disable caching entirely via configuration, without
    /// requiring changes to the application's business logic.
    /// </remarks>
    /// <design>
    /// The design centralizes all caching DI logic. By using the <see cref="IConfiguration"/>, it decouples the
    /// application from specific caching technologies. The use of No-Op implementations for disabled
    /// features ensures that the application remains robust and avoids conditional logic scattered
    /// throughout the codebase.
    /// </design>
    public static class CacheExtensions
    {
        /// <summary>
        /// Scans the application configuration and registers the appropriate cache services and read frequency trackers.
        /// </summary>
        /// <remarks>
        /// This method reads the "CacheProvider" section from the configuration.
        /// - If `CacheProvider:Enabled` is `false`, it registers <see cref="NoOpCacheService"/> and <see cref="NoOpReadFrequencyTracker"/>.
        /// - If `Enabled` is `true`, it uses the `CacheProvider:Provider` value to select the implementation:
        ///   - "REDIS": Registers Redis-based services via <see cref="AddRedisCache"/> and the real <see cref="ReadFrequencyTracker"/>.
        ///   - "INMEMORY": Registers <see cref="InMemoryCacheService"/> and falls back to <see cref="NoOpReadFrequencyTracker"/> as read tracking requires Redis.
        ///   - "NONE" or other values: Registers the No-Op implementations as a safe default.
        /// </remarks>
        /// <param name="services">The <see cref="IServiceCollection"/> to add the services to.</param>
        /// <param name="config">The application's <see cref="IConfiguration"/> instance.</param>
        /// <returns>The same <see cref="IServiceCollection"/> instance for fluent chaining.</returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown if <paramref name="services"/> or <paramref name="config"/> is null.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// Thrown if the provider is set to "Redis" but the Redis connection string is missing or empty.
        /// </exception>
        /// <threadsafety>
        /// This method is not thread-safe and should only be called during the single-threaded application startup phase.
        /// </threadsafety>
        public static IServiceCollection AddConfiguredCache(this IServiceCollection services, IConfiguration config)
        {
            if (services == null) throw new ArgumentNullException(nameof(services));
            if (config == null) throw new ArgumentNullException(nameof(config));

            if (!config.GetValue<bool>("CacheProvider:Enabled"))
            {
                // Cache está DESABILITADO. Registra serviços "NoOp" (nulos).
                services.AddSingleton<ICacheService, NoOpCacheService>();
                services.AddScoped<IReadFrequencyTracker, NoOpReadFrequencyTracker>(); // <-- Usa a implementação NoOp correta
                return services;
            }

            // 2. Cache está HABILITADO. Verifica qual provedor usar.
            string provider = config.GetValue<string>("CacheProvider:Provider") ?? "NONE";

            switch (provider.ToUpperInvariant())
            {
                case "REDIS":
                    services.AddRedisCache(config);
                    // Registra o tracker REAL apenas se o Redis estiver habilitado
                    services.AddScoped<IReadFrequencyTracker, ReadFrequencyTracker>();
                    break;

                case "INMEMORY":
                    services.AddMemoryCache();
                    services.AddSingleton<ICacheService, InMemoryCacheService>();
                    // O tracker de frequência de leitura depende de Redis, então usamos NoOp para InMemory
                    services.AddScoped<IReadFrequencyTracker, NoOpReadFrequencyTracker>();
                    break;

                case "NONE":
                default:
                    services.AddSingleton<ICacheService, NoOpCacheService>();
                    services.AddScoped<IReadFrequencyTracker, NoOpReadFrequencyTracker>();
                    break;
            }

            return services;
        }

        /// <summary>
        /// Registers the services required for Redis-based distributed caching.
        /// </summary>
        /// <remarks>
        /// This method is an internal helper for <see cref="AddConfiguredCache"/>. It performs the following registrations:
        /// 1. Registers <see cref="IConnectionMultiplexer"/> as a singleton for efficient connection management.
        /// 2. Configures the `IDistributedCache` via `AddStackExchangeRedisCache`.
        /// 3. Registers the application's <see cref="ICacheService"/> to use the <see cref="RedisCacheService"/> implementation.
        /// </remarks>
        /// <param name="services">The <see cref="IServiceCollection"/> to add the services to.</param>
        /// <param name="config">The application's configuration, used to retrieve the Redis connection string.</param>
        /// <returns>The same <see cref="IServiceCollection"/> for fluent chaining.</returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown if the 'ConnectionStrings:Redis' configuration is missing or empty.
        /// </exception>
        private static IServiceCollection AddRedisCache(this IServiceCollection services, IConfiguration config)
        {
            var redisConnectionString = config.GetConnectionString("Redis");
            if (string.IsNullOrEmpty(redisConnectionString))
            {
                throw new InvalidOperationException("CacheProvider is 'Redis' but 'ConnectionStrings:Redis' is not configured.");
            }

            // Registra o IConnectionMultiplexer (a dependência que estava faltando)
            services.AddSingleton<IConnectionMultiplexer>(sp => ConnectionMultiplexer.Connect(redisConnectionString));

            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = redisConnectionString;
                options.InstanceName = "StorIA-LITE:";
            });

            services.AddSingleton<ICacheService, RedisCacheService>();

            return services;
        }
    }
}
