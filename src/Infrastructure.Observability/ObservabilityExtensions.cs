using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

using Prometheus;

using Serilog;

namespace StorIA.Infrastructure.Observability
{
    using Serilog.Enrichers.Span;

    /// <summary>
    /// Provides extension methods to configure and integrate the comprehensive observability stack
    /// (Structured Logging, Distributed Tracing, and Application Metrics) into the StorIA platform.
    /// </summary>
    /// <remarks>
    /// This static class orchestrates the setup of three key pillars of observability:
    /// <list type="bullet">
    /// <item><description><b>Logging:</b> Uses Serilog for high-performance structured logging, enriched with trace context.</description></item>
    /// <item><description><b>Tracing:</b> Uses OpenTelemetry to trace requests across service boundaries (ASP.NET, HTTP Client, EF Core).</description></item>
    /// <item><description><b>Metrics:</b> Uses Prometheus to expose runtime metrics and health indicators.</description></item>
    /// </list>
    /// <para>
    /// It is designed to be "Fail-Safe" for optional components (like Jaeger) but strict on core dependencies (like Database connection strings).
    /// </para>
    /// </remarks>
    /// <design>
    /// Centralizes all diagnostic wiring to ensure consistency across environments.
    /// Avoids scattering <c>AddOpenTelemetry</c> or <c>AddSerilog</c> calls throughout <c>Program.cs</c>.
    /// </design>
    public static class ObservabilityExtensions
    {
        /// <summary>
        /// Registers and configures the core observability services (Serilog, OpenTelemetry, HealthChecks) into the dependency injection container.
        /// </summary>
        /// <param name="services">
        /// The <see cref="IServiceCollection"/> contract to register services against. Must not be null.
        /// </param>
        /// <param name="config">
        /// The <see cref="IConfiguration"/> source containing observability settings and connection strings.
        /// Required keys: <c>Observability:Enabled</c>, <c>ConnectionStrings:DefaultConnection</c>.
        /// Optional keys: <c>Observability:Jaeger:Enabled</c>, <c>Observability:Jaeger:AgentHost</c>, <c>Observability:Jaeger:AgentPort</c>.
        /// </param>
        /// <returns>
        /// The same <see cref="IServiceCollection"/> instance for fluent chaining.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown if <paramref name="services"/> or <paramref name="config"/> is null.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// Thrown if the required <c>DefaultConnection</c> connection string is missing, preventing Health Check registration.
        /// </exception>
        /// <remarks>
        /// <para><b>Side Effects:</b></para>
        /// <list type="bullet">
        /// <item><description>Initializes the global static <see cref="Log.Logger"/>.</description></item>
        /// <item><description>Registers <see cref="OpenTelemetry"/> services if enabled in configuration.</description></item>
        /// <item><description>Adds a SQL Server health check with a 3-second timeout.</description></item>
        /// </list>
        /// </remarks>
        /// <performance>
        /// <para>
        /// <b>Tracing Sampling:</b> Configured with a 10% sampling ratio (<c>TraceIdRatioBasedSampler(0.1)</c>) to minimize performance overhead in high-throughput scenarios.
        /// </para>
        /// <para>
        /// <b>Enrichment:</b> Uses <c>Enrich.WithSpan()</c> to correlate logs with traces, avoiding expensive manual context propagation.
        /// </para>
        /// </performance>
        public static IServiceCollection AddObservabilityServices(this IServiceCollection services, IConfiguration config)
        {
            // INTERNAL: Guard clauses for public API contract.
            if (services == null) throw new ArgumentNullException(nameof(services));
            if (config == null) throw new ArgumentNullException(nameof(config));

            // --- Serilog Configuration ---
            // STRATEGY: Initialize the global logger immediately to capture startup errors.
            // ENRICHMENT: 'WithSpan' is critical for correlating logs with OpenTelemetry traces in visualization tools (e.g., Jaeger/Seq).
            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(config)
                .Enrich.FromLogContext()
                .Enrich.WithSpan()
                .Enrich.WithProperty("ApplicationName", "StorIA-LITE.Api")
                .CreateLogger();

            services.AddSerilog(Log.Logger);

            // --- OpenTelemetry Configuration ---
            // FEATURE FLAG: Observability can be globally disabled to reduce resource usage in local dev/testing environments.
            var observabilityEnabled = config.GetValue<bool>("Observability:Enabled");
            if (observabilityEnabled)
            {
                services.AddOpenTelemetry()
                    .ConfigureResource(resource => resource.AddService(serviceName: "storia-lite-api"))
                    .WithTracing(tracing =>
                    {
                        // PERF: ParentBasedSampler respects the sampling decision of the upstream caller.
                        // If no parent, it samples 10% of requests (0.1) to balance visibility vs. overhead.
                        tracing
                            .SetSampler(new ParentBasedSampler(new TraceIdRatioBasedSampler(0.1)))
                            .AddAspNetCoreInstrumentation()
                            .AddHttpClientInstrumentation()
                            // SECURITY WARNING: 'SetDbStatementForText = true' captures SQL queries.
                            // Ensure sensitive data is parameterized to avoid leaking PII in traces.
                            .AddEntityFrameworkCoreInstrumentation(options => options.SetDbStatementForText = true)
                            .AddSource("StorIA-LITE")
                            .AddSource("StorIA.RabbitMq");

                        // OPTIONAL: Jaeger export is conditional.
                        // This allows running the app without a Jaeger agent sidecar (e.g., simple Docker vs. K8s).
                        if (config.GetValue<bool>("Observability:Jaeger:Enabled"))
                        {
                            tracing.AddJaegerExporter(o =>
                            {
                                o.AgentHost = config.GetValue<string>("Observability:Jaeger:AgentHost");
                                o.AgentPort = config.GetValue<int>("Observability:Jaeger:AgentPort");
                            });
                        }
                    });
            }

            // --- Health Checks Configuration ---
            // CONTRACT: The application requires a database connection to be considered "healthy".
            // If 'DefaultConnection' is missing, we Fail-Fast here rather than at runtime.
            var dbConnectionString = config.GetConnectionString("DefaultConnection");
            if (string.IsNullOrEmpty(dbConnectionString))
            {
                throw new InvalidOperationException("Cannot configure HealthChecks: 'DefaultConnection' connection string is missing.");
            }

            services.AddHealthChecks()
                .AddSqlServer(
                    connectionString: dbConnectionString,
                    name: "database",
                    timeout: TimeSpan.FromSeconds(3), // TIMEOUT: Aggressive 3s timeout to prevent health check pile-ups.
                    tags: new[] { "ready" });

            return services;
        }

        /// <summary>
        /// Activates the observability middleware pipeline and maps diagnostic endpoints.
        /// </summary>
        /// <param name="app">
        /// The <see cref="IApplicationBuilder"/> to configure. Must not be null.
        /// </param>
        /// <returns>
        /// The same <see cref="IApplicationBuilder"/> instance for fluent chaining.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown if <paramref name="app"/> is null.
        /// </exception>
        /// <exception cref="InvalidCastException">
        /// Thrown if <paramref name="app"/> does not implement <see cref="IEndpointRouteBuilder"/> (rare, but possible in custom test hosts).
        /// </exception>
        /// <remarks>
        /// <para><b>Middleware Pipeline Order:</b></para>
        /// <list type="number">
        /// <item><description><b>SerilogRequestLogging:</b> Replaces default noisy ASP.NET Core logging with a single structured event per request.</description></item>
        /// <item><description><b>HttpMetrics:</b> Captures RED metrics (Rate, Errors, Duration) for all incoming HTTP requests.</description></item>
        /// </list>
        /// <para><b>Exposed Endpoints:</b></para>
        /// <list type="bullet">
        /// <item><description><c>/metrics</c>: Scrape target for Prometheus.</description></item>
        /// <item><description><c>/health</c>: Liveness/Readiness probe for Kubernetes/Docker.</description></item>
        /// </list>
        /// </remarks>
        public static IApplicationBuilder UseObservability(this IApplicationBuilder app)
        {
            // INTERNAL: Guard clause.
            if (app == null) throw new ArgumentNullException(nameof(app));

            // SERILOG: Uses the "Smart Logging" feature to log only 1 event per request, containing timing, status, and path.
            // This significantly reduces log volume compared to default Microsoft.Extensions.Logging.
            app.UseSerilogRequestLogging();

            // PROMETHEUS: Injects middleware to measure duration and counts of HTTP requests.
            app.UseHttpMetrics();

            // ENDPOINTS: Maps the actual routes for external monitoring systems to scrape/poll.
            var appEndpointBuilder = (IEndpointRouteBuilder)app;

            appEndpointBuilder.MapMetrics();
            appEndpointBuilder.MapHealthChecks("/health");

            return app;
        }
    }
}
