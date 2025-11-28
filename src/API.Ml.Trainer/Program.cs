using System;
using System.Threading.Tasks;
using Amazon;
using Amazon.S3;
using API.Ml.Trainer.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

/// <summary>
/// The entry point for the .NET ML Training Pipeline application.
/// Configures the host, dependency injection, and executes the training workflow.
/// </summary>
public class Program
{
    /// <summary>
    /// The main entry point of the application.
    /// </summary>
    /// <param name="args">Command-line arguments.</param>
    /// <returns>A <see cref="Task"/> representing the execution of the application.</returns>
    public static async Task Main(string[] args)
    {
        Console.WriteLine("--- Starting .NET ML Training Pipeline ---");

        var host = CreateHostBuilder(args).Build();

        // EXECUTION:
        // 1. Resolve and execute Data Generation/Upload
        // 2. Resolve and execute Model Training (which includes download, train, save, log)
        // Service resolution will now trigger the URI validation logic in DI configuration.

        var minioService = host.Services.GetRequiredService<IMinioService>();
        await minioService.GenerateAndUploadDataAsync();

        var trainingService = host.Services.GetRequiredService<ITrainingService>();
        await trainingService.TrainModelAsync("FraudDetectionModel.zip");

        Console.WriteLine("--- .NET ML Training Pipeline Finished Successfully ---");
    }

    /// <summary>
    /// Creates and configures the host builder.
    /// </summary>
    /// <param name="args">Command-line arguments.</param>
    /// <returns>An <see cref="IHostBuilder"/> configured with default settings and application services.</returns>
    public static IHostBuilder CreateHostBuilder(string[] args) =>
        Host.CreateDefaultBuilder(args)
            .ConfigureServices((hostContext, services) =>
            {
                // S3 CLIENT:
                // Registers the AmazonS3Client as a singleton.
                // Performs validation on the endpoint URL to ensure fast failure if configuration is invalid.
                services.AddSingleton<IAmazonS3>(sp =>
                {
                    var configuration = sp.GetRequiredService<IConfiguration>();
                    var minioEndpointUrl = configuration["MLFLOW_S3_ENDPOINT_URL"] ?? "http://minio:9000";

                    // VALIDATION:
                    // Fail-fast if the provided URL is not a valid absolute URI.
                    if (!Uri.TryCreate(minioEndpointUrl, UriKind.Absolute, out _))
                    {
                        throw new ArgumentException($"The provided S3 endpoint URL '{minioEndpointUrl}' is not a valid URI.");
                    }

                    var awsAccessKeyId = configuration["AWS_ACCESS_KEY_ID"] ?? "storia_dev";
                    var awsSecretAccessKey = configuration["AWS_SECRET_ACCESS_KEY"] ?? "SuperDevPassword123";

                    var s3Config = new AmazonS3Config
                    {
                        RegionEndpoint = RegionEndpoint.USEast1, // Default region, MinIO often ignores this but SDK requires it.
                        ServiceURL = minioEndpointUrl,
                        ForcePathStyle = true, // Required for MinIO
                    };
                    return new AmazonS3Client(awsAccessKeyId, awsSecretAccessKey, s3Config);
                });

                services.AddSingleton<IMinioService, MinioService>();

                // HTTP CLIENT:
                // Registers a typed HttpClient for MlflowService.
                // Validates the tracking URI during registration.
                services.AddHttpClient<IMlflowService, MlflowService>((sp, client) =>
                {
                    var configuration = sp.GetRequiredService<IConfiguration>();
                    var mlflowTrackingUri = configuration["MLFLOW_TRACKING_URI"] ?? "http://mlflow:5000";

                    // VALIDATION:
                    // Ensure the tracking URI is valid and uses HTTP/HTTPS scheme.
                    if (!Uri.TryCreate(mlflowTrackingUri, UriKind.Absolute, out var uri) || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
                    {
                        throw new UriFormatException($"Invalid URI: The URI '{mlflowTrackingUri}' is not a valid http/https URI.");
                    }
                    client.BaseAddress = uri;
                });

                services.AddSingleton<ITrainingService, TrainingService>();
            });
}
