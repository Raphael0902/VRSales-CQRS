using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using StorIA.DataLake.Sink;
using StorIA.DataLake.Sink.Abstractions;
using StorIA.DataLake.Sink.Services;

/// <summary>
/// Entry point for the Data Lake Sink worker service.
/// </summary>
/// <remarks>
/// This application runs as a background daemon (Worker Service).
/// It is responsible for:
/// 1. Bootstrapping the Dependency Injection container.
/// 2. Configuring configuration sources (appsettings.json, Environment Variables).
/// 3. Starting the <see cref="DataLakeSinkWorker"/> background service.
/// </remarks>

// HOST CONSTRUCTION:
// CreateDefaultBuilder sets up:
// - Kestrel (not used here, but part of defaults)
// - Logging (Console, Debug, EventSource)
// - Configuration (appsettings.json, env vars, command line args)
// - Dependency Injection
IHost host = Host.CreateDefaultBuilder(args)
    .ConfigureServices(services =>
    {
        // WORKER REGISTRATION:
        // Registers the main background loop. This service is started automatically by the Host.
        services.AddHostedService<DataLakeSinkWorker>();

        // INFRASTRUCTURE SERVICES:
        // Registered as Singleton because they are stateless or manage their own thread-safe state.

        // S3 Storage: Handles connection pooling to S3/MinIO.
        services.AddSingleton<IDataLakeStorageService, S3DataLakeStorageService>();

        // Kafka Factory: Creates consumer instances on demand.
        services.AddSingleton<IKafkaConsumerFactory, KafkaConsumerFactory>();
    })
    .Build();

// EXECUTION:
// Blocks the calling thread until the application is stopped (SIGINT/SIGTERM).
host.Run();
