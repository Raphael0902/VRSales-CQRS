using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using Serilog;

using Storia.Analytics.Processor;
using Storia.Analytics.Processor.Abstractions;
using Storia.Analytics.Processor.Persistence;
using Storia.Analytics.Processor.Services;
using Storia.Analytics.Processor.Services.Transformations;

// --- Serilog Bootstrap Logger ---
// Initialize the logger immediately to capture startup errors (e.g., config loading failures).
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    // --- Application Initialization ---
    // Using HostApplicationBuilder for a modern, high-performance host setup.
    var builder = Host.CreateApplicationBuilder(args);

    // --- Configuration Setup ---
    builder.Configuration
        .SetBasePath(Directory.GetCurrentDirectory())
        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
        .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
        .AddEnvironmentVariables();

    // --- Logging Configuration ---
    // Reconfigure Serilog to use the loaded configuration (e.g., Logstash sink, file paths).
    builder.Services.AddSerilog(new LoggerConfiguration()
        .ReadFrom.Configuration(builder.Configuration)
        .Enrich.FromLogContext()
        .Enrich.WithProperty("ApplicationName", "Storia.Analytics.Processor")
        .CreateLogger());

    // --- Core Services Registration ---

    // DLQ Service: Singleton as it manages a thread-safe Kafka producer.
    builder.Services.AddSingleton<IDlqService, KafkaDlqService>();

    // Analytics Repository: Scoped to the unit-of-work (batch processing scope).
    builder.Services.AddScoped<IAnalyticsRepository, ClickHouseAnalyticsRepository>();

    // Event Hydrator: Scoped to leverage the repository if needed in future extensions.
    builder.Services.AddScoped<EventHydrator>();

    // Strategy Registry: Singleton as it is a read-only lookup table after startup.
    builder.Services.AddSingleton<TransformationStrategyRegistry>();

    // --- Dynamic Strategy Registration ---
    // Automatically scan assembly for all implementations of IEventTransformationStrategy.
    // This allows adding new strategies by simply creating a class, following the Open/Closed Principle.
    builder.Services.Scan(scan => scan
        .FromAssemblyOf<OrderCreatedTransformationStrategy>()
        .AddClasses(classes => classes.AssignableTo<IEventTransformationStrategy>())
        .AsImplementedInterfaces()
        .WithScopedLifetime());

    // --- Background Workers ---
    // The main engine that drives the application.
    builder.Services.AddHostedService<EventConsumerWorker>();

    Log.Information("Building Analytics Processor Host...");
    var host = builder.Build();

    Log.Information("Starting Analytics Processor Host...");
    host.Run();
}
catch (System.Exception ex)
{
    // Ensure fatal errors are logged before process exit.
    Log.Fatal(ex, "Analytics Processor host terminated unexpectedly.");
}
finally
{
    // Flush logs to ensure no data is lost during shutdown.
    Log.CloseAndFlush();
}
