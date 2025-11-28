using System;

using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using StorIA.API.Middleware;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Application.Interfaces.Repositories;
using StorIA.Core.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;
using StorIA.Infrastructure.Persistence.EntityFrameworkCore;
using StorIA.Infrastructure.Persistence.MongoDB;
using StorIA.Infrastructure.Persistence.MySql;
using StorIA.Infrastructure.Persistence.Oracle;
using StorIA.Infrastructure.Persistence.PostgreSql;
using StorIA.Infrastructure.Persistence.SqlServer;

namespace StorIA.Api.Extensions
{
    /// <summary>
    /// Extension methods for configuring database persistence services.
    /// </summary>
    public static class DatabaseExtensions
    {
        /// <summary>
        /// Configures the database provider and registers related services (DbContext, Repositories, UnitOfWork).
        /// </summary>
        /// <remarks>
        /// <para>
        /// This method supports multiple database providers (PostgreSQL, SQL Server, MySQL, Oracle, MongoDB)
        /// and switches between them based on the <c>DatabaseProvider:Provider</c> configuration setting.
        /// </para>
        /// <para>
        /// For Entity Framework Core providers, it implements a **Fail-Close** data residency policy:
        /// if a target region is specified in the request header, a corresponding regional connection string must exist,
        /// otherwise the operation is halted.
        /// </para>
        /// </remarks>
        /// <param name="services">The service collection to add services to.</param>
        /// <param name="configuration">The application configuration.</param>
        /// <returns>The updated service collection.</returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown if the provider is not configured, is unsupported, or if a required connection string is missing (Fail-Close).
        /// </exception>
        public static IServiceCollection AddDatabaseProvider(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var provider = configuration.GetValue<string>("DatabaseProvider:Provider")?.ToLowerInvariant()
                ?? throw new InvalidOperationException("Database provider not configured.");

            // EF CORE CONFIGURATION:
            // For relational providers, we configure the DbContext dynamically to support data residency.
            if (provider != "mongodb")
            {
                services.AddScoped<EncryptableEntityInterceptor>();
                services.AddHttpContextAccessor(); // Needed to resolve the region from the request header.

                // DYNAMIC CONTEXT CONFIGURATION:
                // This delegate is executed for every request scope, allowing us to select the connection string at runtime.
                Action<IServiceProvider, DbContextOptionsBuilder> configureDbContextOptions = (serviceProvider, options) =>
                {
                    var httpContextAccessor = serviceProvider.GetRequiredService<IHttpContextAccessor>();
                    var httpContext = httpContextAccessor.HttpContext;
                    string connectionString;

                    // DATA RESIDENCY CHECK:
                    // Check for the 'X-Storia-Target-Region' header to determine the target database region.
                    if (httpContext != null && httpContext.Request.Headers.TryGetValue("X-Storia-Target-Region", out var regionHeaderValue))
                    {
                        var region = regionHeaderValue.ToString();
                        var regionalConnectionStringName = $"DefaultConnection_{region}";
                        connectionString = configuration.GetConnectionString(regionalConnectionStringName)!;

                        // FAIL-CLOSE POLICY:
                        // If a region is requested but no connection string is defined for it, we MUST fail.
                        // Proceeding with a default connection would violate data residency laws.
                        if (string.IsNullOrEmpty(connectionString))
                        {
                            throw new InvalidOperationException($"FATAL: A target region '{region}' was specified, but no corresponding connection string '{regionalConnectionStringName}' was found. Halting operation to prevent data residency violation.");
                        }
                    }
                    else
                    {
                        // FALLBACK:
                        // If no region is specified, use the default connection string.
                        // This is typical for non-tenant-specific requests or background jobs.
                        connectionString = configuration.GetConnectionString("DefaultConnection")!;
                        if (string.IsNullOrEmpty(connectionString))
                        {
                            throw new InvalidOperationException("Default connection string 'DefaultConnection' not found.");
                        }
                    }

                    // PROVIDER CONFIGURATION:
                    // Configure the options for the specific provider, setting the migrations assembly to the provider's project.
                    switch (provider)
                    {
                        case "postgresql":
                            options.UseNpgsql(connectionString, b => b.MigrationsAssembly(typeof(PostgreSqlDbContext).Assembly.FullName));
                            break;
                        case "sqlserver":
                            options.UseSqlServer(connectionString, b => b.MigrationsAssembly(typeof(SqlServerDbContext).Assembly.FullName));
                            break;
                        case "mysql":
                            // Note: ServerVersion.AutoDetect requires a live connection. In a production setup where the DB might not be reachable at startup,
                            // a fixed version should be used or configured.
                            options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString), b => b.MigrationsAssembly(typeof(MySqlDbContext).Assembly.FullName));
                            break;
                        case "oracle":
                            options.UseOracle(connectionString, b => b.MigrationsAssembly(typeof(OracleDbContext).Assembly.FullName));
                            break;
                        default:
                            throw new InvalidOperationException($"Unsupported EF Core database provider: {provider}");
                    }

                    // INTERCEPTORS:
                    // Register the encryption interceptor to handle transparent field-level encryption.
                    options.AddInterceptors(serviceProvider.GetRequiredService<EncryptableEntityInterceptor>());
                };

                // DEPENDENCY INJECTION MAPPING:
                // We register the concrete context type AND map the abstract AppDbContext to it.
                // This enables the 'Liskov Substitution Principle' in our DI container:
                // services requesting 'AppDbContext' get the configured 'PostgreSqlDbContext' (or other).
                switch (provider)
                {
                    case "postgresql":
                        services.AddDbContext<PostgreSqlDbContext>(configureDbContextOptions);
                        services.AddScoped<AppDbContext>(p => p.GetRequiredService<PostgreSqlDbContext>());
                        break;
                    case "sqlserver":
                        services.AddDbContext<SqlServerDbContext>(configureDbContextOptions);
                        services.AddScoped<AppDbContext>(p => p.GetRequiredService<SqlServerDbContext>());
                        break;
                    case "mysql":
                        services.AddDbContext<MySqlDbContext>(configureDbContextOptions);
                        services.AddScoped<AppDbContext>(p => p.GetRequiredService<MySqlDbContext>());
                        break;
                    case "oracle":
                        services.AddDbContext<OracleDbContext>(configureDbContextOptions);
                        services.AddScoped<AppDbContext>(p => p.GetRequiredService<OracleDbContext>());
                        break;
                    default:
                        throw new InvalidOperationException($"Unsupported EF Core database provider: {provider}");
                }
            }

            // NON-EF CORE PROVIDERS:
            switch (provider)
            {
                case "mongodb":
                    services.AddSingleton<MongoContext>();
                    services.AddScoped<IEventStore, MongoEventStore>();
                    services.AddScoped(typeof(IAggregateRepository<>), typeof(AggregateRepository<>));
                    services.AddScoped(typeof(IReadModelRepository<>), typeof(MongoReadModelRepository<>));
                    services.AddScoped<IUnitOfWork, MongoUnitOfWork>(); // Note: This is a placeholder implementation.
                    break;

                // EF Core common services are registered in the Infrastructure layer (AddInfrastructure),
                // so we don't need to re-register them here.
                case "postgresql":
                case "sqlserver":
                case "mysql":
                case "oracle":
                    break;

                default:
                    throw new InvalidOperationException($"Unsupported database provider: {provider}");
            }

            return services;
        }
    }
}
