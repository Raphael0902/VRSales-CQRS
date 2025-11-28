using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Configuration;
using Microsoft.ML.Data;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace API.Ml.Trainer.Services
{
    /// <summary>
    /// Provides a concrete implementation of <see cref="IMlflowService"/> using the MLflow REST API v2.0.
    /// Manages experiment tracking, run creation, metric logging, and artifact storage.
    /// </summary>
    /// <remarks>
    /// This service acts as a bridge between the .NET application and the MLflow Tracking Server.
    /// It handles the JSON serialization/deserialization required by the API and manages
    /// artifact upload to the underlying S3 storage used by MLflow.
    /// </remarks>
    /// <threadsafety>
    /// This class is thread-safe as long as the injected <see cref="HttpClient"/> and <see cref="IAmazonS3"/> are thread-safe.
    /// </threadsafety>
    public class MlflowService : IMlflowService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly IAmazonS3 _s3Client;
        private readonly string _baseUri;

        /// <summary>
        /// Initializes a new instance of the <see cref="MlflowService"/> class.
        /// </summary>
        /// <param name="httpClient">
        /// The HTTP client used for REST API calls to MLflow.
        /// Should be pre-configured with the base address if possible, though this class sets it manually.
        /// </param>
        /// <param name="configuration">
        /// Configuration source for retrieving the 'MLFLOW_TRACKING_URI'.
        /// </param>
        /// <param name="s3Client">
        /// The S3 client used for uploading model artifacts directly to the storage backend.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown if any of the dependencies are null.
        /// </exception>
        public MlflowService(HttpClient httpClient, IConfiguration configuration, IAmazonS3 s3Client)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            _s3Client = s3Client ?? throw new ArgumentNullException(nameof(s3Client));

            // CONFIGURATION:
            // Fallback to "http://mlflow:5000" if the environment variable is not set.
            // TrimEnd ensures consistent path concatenation later.
            _baseUri = (_configuration["MLFLOW_TRACKING_URI"] ?? "http://mlflow:5000").TrimEnd('/');
        }

        /// <inheritdoc />
        public async Task LogToMlflowAsync(CalibratedBinaryClassificationMetrics metrics)
        {
            if (metrics == null) throw new ArgumentNullException(nameof(metrics));

            // METADATA:
            // Hardcoded experiment and model names for this specific training pipeline.
            var experimentName = "Fraud Detection";
            var registeredModelName = "fraud-detection-model";
            var modelFileName = "FraudDetectionModel.zip";

            Console.WriteLine("Logging model and metrics to MLflow...");

            // WORKFLOW:
            // 1. Get or Create Experiment -> 2. Create Run -> 3. Log Data -> 4. Upload Artifacts -> 5. Register Model
            var experimentId = await GetOrCreateExperimentAsync(experimentName);
            var runId = await CreateRunAsync(experimentId);

            Console.WriteLine($"Created MLflow Run with ID: {runId}");

            // METRICS:
            // Log key performance indicators.
            await LogMetricAsync(runId, "accuracy", metrics.Accuracy);
            await LogMetricAsync(runId, "auc", metrics.AreaUnderRocCurve);

            // PARAMETERS:
            // Log configuration used for training (hyperparameters, algorithm type).
            await LogParamAsync(runId, "model_type", "FastTree");

            // ARTIFACTS:
            // Upload the physical .zip file of the model.
            await LogArtifactAsync(runId, modelFileName, "model");

            // REGISTRY:
            // Version the model for deployment tracking.
            await CreateRegisteredModelAsync(registeredModelName);
            var modelVersion = await CreateModelVersionAsync(registeredModelName, $"runs:/{runId}/model", runId);

            Console.WriteLine($"Successfully logged model. Registered as '{registeredModelName}' Version {modelVersion}.");
        }

        /// <summary>
        /// Retrieves the ID of an existing experiment or creates a new one if it doesn't exist.
        /// </summary>
        /// <param name="name">The name of the experiment.</param>
        /// <returns>The unique experiment ID.</returns>
        /// <exception cref="InvalidOperationException">If the experiment ID cannot be parsed.</exception>
        private async Task<string> GetOrCreateExperimentAsync(string name)
        {
            // API CALL: LIST EXPERIMENTS
            var response = await _httpClient.GetAsync($"{_baseUri}/api/2.0/mlflow/experiments/list");
            response.EnsureSuccessStatusCode();

            var listResponse = await response.Content.ReadAsStringAsync();
            var listJson = JObject.Parse(listResponse);

            // SEARCH:
            // Client-side filtering of experiments. MLflow API also supports search filters but this is sufficient for small lists.
            var existingExperiment = listJson["experiments"]?.FirstOrDefault(e => e.Value<string>("name") == name);

            if (existingExperiment != null)
            {
                var existingId = existingExperiment.Value<string>("experiment_id");
                if (!string.IsNullOrEmpty(existingId))
                    return existingId;
            }

            // API CALL: CREATE EXPERIMENT
            var createResponse = await _httpClient.PostAsync($"{_baseUri}/api/2.0/mlflow/experiments/create",
                new StringContent(JsonConvert.SerializeObject(new { name }), Encoding.UTF8, "application/json"));
            createResponse.EnsureSuccessStatusCode();

            var createJson = JObject.Parse(await createResponse.Content.ReadAsStringAsync());
            var newId = createJson.Value<string>("experiment_id");

            return newId ?? throw new InvalidOperationException("Could not retrieve experiment_id from MLflow API response.");
        }

        /// <summary>
        /// Starts a new run within the specified experiment.
        /// </summary>
        /// <param name="experimentId">The ID of the experiment.</param>
        /// <returns>The unique run ID.</returns>
        private async Task<string> CreateRunAsync(string experimentId)
        {
            var response = await _httpClient.PostAsync($"{_baseUri}/api/2.0/mlflow/runs/create",
                new StringContent(JsonConvert.SerializeObject(new { experiment_id = experimentId }), Encoding.UTF8, "application/json"));
            response.EnsureSuccessStatusCode();

            var jsonResponse = JObject.Parse(await response.Content.ReadAsStringAsync());
            var runId = jsonResponse.SelectToken("run.info.run_id")?.Value<string>();

            return runId ?? throw new InvalidOperationException("Could not retrieve run_id from MLflow API response.");
        }

        /// <summary>
        /// Logs a numerical metric to the current run.
        /// </summary>
        private async Task LogMetricAsync(string runId, string key, double value)
        {
            var response = await _httpClient.PostAsync($"{_baseUri}/api/2.0/mlflow/runs/log-metric",
                new StringContent(JsonConvert.SerializeObject(new { run_id = runId, key, value }), Encoding.UTF8, "application/json"));
            response.EnsureSuccessStatusCode();
        }

        /// <summary>
        /// Logs a string parameter (hyperparameter or metadata) to the current run.
        /// </summary>
        private async Task LogParamAsync(string runId, string key, string value)
        {
            var response = await _httpClient.PostAsync($"{_baseUri}/api/2.0/mlflow/runs/log-param",
                new StringContent(JsonConvert.SerializeObject(new { run_id = runId, key, value }), Encoding.UTF8, "application/json"));
            response.EnsureSuccessStatusCode();
        }

        /// <summary>
        /// Uploads a local file as an artifact for the run.
        /// Resolves the artifact location from MLflow and uploads directly to S3.
        /// </summary>
        /// <remarks>
        /// This bypasses the MLflow Tracking Server for the actual file transfer to improve performance
        /// and reduce load on the tracking server, assuming the client has direct S3 access.
        /// </remarks>
        private async Task LogArtifactAsync(string runId, string localPath, string artifactPath)
        {
            var fileName = Path.GetFileName(localPath);

            // DISCOVERY:
            // Query MLflow to find out where artifacts for this run should be stored (the S3 bucket/prefix).
            var response = await _httpClient.GetAsync($"{_baseUri}/api/2.0/mlflow/artifacts/list?run_id={runId}");
            response.EnsureSuccessStatusCode();

            var listResponse = await response.Content.ReadAsStringAsync();
            var rootArtifactUri = JObject.Parse(listResponse).Value<string>("root_uri");

            if (string.IsNullOrEmpty(rootArtifactUri))
                throw new InvalidOperationException("Could not retrieve root_uri from MLflow API response.");

            // PARSING:
            // Assumes root_uri is in s3:// format. Extracts bucket and key prefix.
            string artifactBucket = new Uri(rootArtifactUri).Host;
            string key = $"{new Uri(rootArtifactUri).AbsolutePath.TrimStart('/')}/{artifactPath}/{fileName}";

            // DIRECT UPLOAD:
            await _s3Client.PutObjectAsync(new PutObjectRequest
            {
                BucketName = artifactBucket,
                Key = key,
                FilePath = localPath
            });
            Console.WriteLine($"Artifact uploaded to s3://{artifactBucket}/{key}");
        }

        /// <summary>
        /// Creates a registered model entry if it doesn't already exist.
        /// </summary>
        private async Task CreateRegisteredModelAsync(string name)
        {
            try
            {
                var response = await _httpClient.PostAsync($"{_baseUri}/api/2.0/mlflow/registered-models/create",
                    new StringContent(JsonConvert.SerializeObject(new { name }), Encoding.UTF8, "application/json"));
                response.EnsureSuccessStatusCode();
            }
            catch (HttpRequestException ex) when (ex.Message.Contains("RESOURCE_ALREADY_EXISTS"))
            {
                // IDEMPOTENCY:
                // Ignore errors if the model already exists. The API returns a specific error code/message.
                // Note: Parsing exception message is brittle but required if the status code is generic (e.g. 400).
            }
        }

        /// <summary>
        /// Creates a new version of the registered model pointing to the artifact in the specified run.
        /// </summary>
        /// <returns>The version string of the newly created model version.</returns>
        private async Task<string> CreateModelVersionAsync(string name, string source, string runId)
        {
            var response = await _httpClient.PostAsync($"{_baseUri}/api/2.0/mlflow/model-versions/create",
                new StringContent(JsonConvert.SerializeObject(new { name, source, run_id = runId }), Encoding.UTF8, "application/json"));
            response.EnsureSuccessStatusCode();

            var jsonResponse = JObject.Parse(await response.Content.ReadAsStringAsync());
            var version = jsonResponse.SelectToken("model_version.version")?.Value<string>();

            return version ?? throw new InvalidOperationException("Could not retrieve model version from MLflow API response.");
        }
    }
}
