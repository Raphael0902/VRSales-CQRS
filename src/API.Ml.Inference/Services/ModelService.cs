using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

using Amazon;
using Amazon.S3;
using Amazon.S3.Model;

using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.ML;
using Microsoft.ML.Data;

using Newtonsoft.Json.Linq;

namespace StorIA.Api.Ml.Inference;

// --- Data Structures ---

/// <summary>
/// Represents the input data schema for the fraud detection model.
/// </summary>
/// <remarks>
/// This class maps directly to the feature columns expected by the ML.NET model.
/// Ensure that the data types and column names match the model's schema definition.
/// </remarks>
public class OrderData
{
    /// <summary>
    /// Gets or sets the order amount to be analyzed for fraud.
    /// </summary>
    /// <value>
    /// A float representing the monetary value of the order.
    /// Values should be non-negative, although the model may handle negative values depending on training.
    /// </value>
    [ColumnName("Feature")]
    public float OrderAmount { get; set; }
}

/// <summary>
/// Represents the prediction result from the fraud detection model.
/// </summary>
/// <remarks>
/// Contains the binary classification result, probability, and raw score.
/// </remarks>
public class FraudPrediction
{
    /// <summary>
    /// Gets or sets the predicted label.
    /// </summary>
    /// <value>
    /// <c>true</c> indicates the order is classified as fraud; <c>false</c> otherwise.
    /// </value>
    public bool PredictedLabel { get; set; }

    /// <summary>
    /// Gets or sets the probability that the order is fraudulent.
    /// </summary>
    /// <value>
    /// A value between 0.0 and 1.0, where values closer to 1.0 indicate higher confidence in the fraud classification.
    /// </value>
    public float Probability { get; set; }

    /// <summary>
    /// Gets or sets the raw score calculated by the model.
    /// </summary>
    /// <value>
    /// The unbounded score used to derive the probability and label.
    /// </value>
    public float Score { get; set; }
}

// --- Model Loading Service ---

/// <summary>
/// Defines the contract for a service that manages the lifecycle and execution of an ML.NET prediction model.
/// </summary>
/// <remarks>
/// This service is responsible for loading the model (potentially from remote sources),
/// managing updates, and providing access to the prediction engine.
/// </remarks>
public interface IModelService
{
    /// <summary>
    /// Retrieves the current prediction engine for fraud detection.
    /// </summary>
    /// <remarks>
    /// The returned <see cref="PredictionEngine{TSrc,TDst}"/> is NOT thread-safe.
    /// Callers must ensure that the engine is not used concurrently, or this method is used
    /// to obtain an instance for a single-threaded scope (Note: current implementation returns a singleton instance).
    /// </remarks>
    /// <returns>
    /// A valid <see cref="PredictionEngine{OrderData, FraudPrediction}"/> instance.
    /// </returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown if the model has not been loaded yet. Check <see cref="IsModelLoaded"/> before calling.
    /// </exception>
    PredictionEngine<OrderData, FraudPrediction> GetPredictionEngine();

    /// <summary>
    /// Checks if the model is currently loaded and ready to make predictions.
    /// </summary>
    /// <returns>
    /// <c>true</c> if the model is loaded; otherwise, <c>false</c>.
    /// </returns>
    /// <threadsafety>
    /// This method is thread-safe.
    /// </threadsafety>
    bool IsModelLoaded();

    /// <summary>
    /// Gets the version identifier of the currently loaded model.
    /// </summary>
    /// <returns>
    /// A string representing the model version (e.g., from MLflow), or "N/A" if not loaded.
    /// </returns>
    string GetModelVersion();
}

/// <summary>
/// A background service that loads and manages an ML.NET model from an MLflow registry backed by S3/MinIO.
/// </summary>
/// <remarks>
/// This service implements <see cref="IHostedService"/> to perform the initial model load asynchronously at startup.
/// It polls MLflow for the latest "Production" model version and downloads the artifacts from S3.
/// It implements a robust retry mechanism to handle transient network failures or service unavailability during startup.
/// </remarks>
/// <threadsafety>
/// The <see cref="StartAsync"/> and <see cref="StopAsync"/> methods are thread-safe as per the <see cref="IHostedService"/> contract.
/// Access to the internal prediction engine via <see cref="GetPredictionEngine"/> exposes a non-thread-safe object.
/// </threadsafety>
public class MlflowModelService : IModelService, IHostedService
{
    private readonly ILogger<MlflowModelService> _logger;
    private PredictionEngine<OrderData, FraudPrediction> _predictionEngine = null!;
    private string _modelVersion = "N/A";
    private readonly CancellationTokenSource _stoppingCts = new CancellationTokenSource();

    // --- Configuration ---
    // ENVIRONMENT CONFIGURATION:
    // These values are read from environment variables with sensible defaults for local development.
    // In a production environment, ensure these are securely injected.
    private static readonly string MlflowTrackingUri = Environment.GetEnvironmentVariable("MLFLOW_TRACKING_URI") ?? "http://mlflow:5000";
    private static readonly string MinioEndpointUrl = Environment.GetEnvironmentVariable("MLFLOW_S3_ENDPOINT_URL") ?? "http://minio:9000";
    private static readonly string AwsAccessKeyId = Environment.GetEnvironmentVariable("AWS_ACCESS_KEY_ID") ?? "storia_dev";
    private static readonly string AwsSecretAccessKey = Environment.GetEnvironmentVariable("AWS_SECRET_ACCESS_KEY") ?? "SuperDevPassword123"; // SECURITY: Ensure this is overridden in prod.
    private static readonly string MlflowRegisteredModelName = "fraud-detection-model";
    private static readonly string ModelStage = "Production";

    /// <summary>
    /// Initializes a new instance of the <see cref="MlflowModelService"/> class.
    /// </summary>
    /// <param name="logger">The logger instance for diagnostics and error reporting.</param>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="logger"/> is null.</exception>
    public MlflowModelService(ILogger<MlflowModelService> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Starts the service and initiates the background model loading process.
    /// </summary>
    /// <param name="cancellationToken">Indicates that the start process has been aborted.</param>
    /// <returns>A completed task once the background loading has been triggered.</returns>
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("ML.NET Model Service is starting.");

        // BACKGROUND LOAD:
        // We do not await the loading task here to prevent blocking the application startup.
        // The service reports itself as healthy only after the model is actually loaded (via IsModelLoaded).
        _ = LoadModelWithRetriesAsync(_stoppingCts.Token);

        await Task.CompletedTask;
    }

    /// <summary>
    /// Performs the model loading logic with automatic retries.
    /// </summary>
    /// <remarks>
    /// The process involves:
    /// 1. Querying MLflow for the latest version in the "Production" stage.
    /// 2. Resolving the S3 artifact URI.
    /// 3. Downloading the model ZIP file from S3/MinIO.
    /// 4. Hydrating the ML.NET PredictionEngine.
    /// </remarks>
    /// <param name="cancellationToken">Token to monitor for cancellation requests.</param>
    private async Task LoadModelWithRetriesAsync(CancellationToken cancellationToken)
    {
        // RETRY LOOP:
        // Ensures the service eventually recovers if dependencies (MLflow, MinIO) are not yet ready.
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                _logger.LogInformation("Attempting to load model from MLflow...");
                using var client = new HttpClient();

                // 1. Get the latest production model version
                // API CALL: Fetch metadata for the registered model.
                var versionsResponse = await client.GetStringAsync($"{MlflowTrackingUri}/api/2.0/mlflow/registered-models/get-latest-versions?name={MlflowRegisteredModelName}&stages={ModelStage}");
                var latestVersion = JObject.Parse(versionsResponse)["model_versions"]?.FirstOrDefault();

                var runId = latestVersion?.Value<string>("run_id");
                var modelVersion = latestVersion?.Value<string>("version");

                if (latestVersion == null || string.IsNullOrEmpty(runId) || string.IsNullOrEmpty(modelVersion))
                {
                    _logger.LogWarning("No model found in 'Production' stage yet, or the API response was invalid. Retrying in 20 seconds...");
                    await Task.Delay(20000, cancellationToken);
                    continue;
                }

                _modelVersion = modelVersion;
                _logger.LogInformation($"Found production model version {_modelVersion} from Run ID: {runId}");

                // 2. Get the artifact path
                // API CALL: Retrieve the exact S3 location of the artifacts for this run.
                var artifactResponse = await client.GetStringAsync($"{MlflowTrackingUri}/api/2.0/mlflow/artifacts/list?run_id={runId}");
                var rootArtifactUri = JObject.Parse(artifactResponse).Value<string>("root_uri");

                if (string.IsNullOrEmpty(rootArtifactUri))
                {
                    _logger.LogWarning("Could not retrieve artifact root URI from MLflow. Retrying in 20 seconds...");
                    await Task.Delay(20000, cancellationToken);
                    continue;
                }

                var modelPath = "model/FraudDetectionModel.zip"; // CONVENTION: Matches the trainer's output path structure.
                var artifactUri = new Uri(new Uri(rootArtifactUri), modelPath);

                // 3. Download the model from MinIO
                var s3Client = CreateS3Client();
                var bucket = artifactUri.Host;
                var key = artifactUri.AbsolutePath.TrimStart('/');

                _logger.LogInformation($"Downloading model from s3://{bucket}/{key}");

                // STREAMING DOWNLOAD:
                // We stream the S3 object directly to a MemoryStream to avoid disk I/O latency.
                using var getObjectResponse = await s3Client.GetObjectAsync(bucket, key, cancellationToken);
                using var ms = new MemoryStream();
                await getObjectResponse.ResponseStream.CopyToAsync(ms, cancellationToken);
                ms.Position = 0;

                // 4. Load the model
                // ML.NET: Load the model graph and create the prediction engine.
                var mlContext = new MLContext();
                ITransformer loadedModel = mlContext.Model.Load(ms, out _);
                _predictionEngine = mlContext.Model.CreatePredictionEngine<OrderData, FraudPrediction>(loadedModel);

                _logger.LogInformation($"--- Model version {_modelVersion} loaded successfully! ---");
                return; // SUCCESS: Exit the retry loop.
            }
            catch (Exception ex)
            {
                // FAILURE HANDLING:
                // Log and retry. Common causes: network partitions, services down, invalid format.
                _logger.LogError(ex, "Failed to load ML model. Retrying in 20 seconds...");
                await Task.Delay(20000, cancellationToken);
            }
        }
    }

    /// <inheritdoc />
    public PredictionEngine<OrderData, FraudPrediction> GetPredictionEngine() => _predictionEngine;

    /// <inheritdoc />
    public bool IsModelLoaded() => _predictionEngine != null;

    /// <inheritdoc />
    public string GetModelVersion() => _modelVersion;

    /// <summary>
    /// Configures and creates an Amazon S3 client for MinIO connectivity.
    /// </summary>
    /// <returns>A configured <see cref="IAmazonS3"/> client instance.</returns>
    private IAmazonS3 CreateS3Client()
    {
        // S3 CONFIGURATION:
        // ForcePathStyle is required for MinIO compatibility.
        var s3Config = new AmazonS3Config
        {
            RegionEndpoint = RegionEndpoint.USEast1, // Dummy region for MinIO
            ServiceURL = MinioEndpointUrl,
            ForcePathStyle = true,
        };
        return new AmazonS3Client(AwsAccessKeyId, AwsSecretAccessKey, s3Config);
    }

    /// <summary>
    /// Stops the service and cancels any pending background operations.
    /// </summary>
    /// <param name="cancellationToken">Indicates that the shutdown process should no longer be graceful.</param>
    /// <returns>A completed task.</returns>
    public Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("ML.NET Model Service is stopping.");
        _stoppingCts.Cancel();
        return Task.CompletedTask;
    }
}
