using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using Amazon.S3;
using Amazon.S3.Model;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

using StorIA.DataLake.Sink.Abstractions;

namespace StorIA.DataLake.Sink.Services;

/// <summary>
/// Implements data lake storage using an S3-compatible object storage service (e.g., AWS S3, MinIO).
/// </summary>
/// <remarks>
/// This service handles the authentication, connection, and object upload to the configured S3 bucket.
/// It persists batches as individual JSONL (JSON Lines) files with timestamp-based naming for easy partitioning.
/// </remarks>
public class S3DataLakeStorageService : IDataLakeStorageService
{
    private readonly ILogger<S3DataLakeStorageService> _logger;
    private readonly IAmazonS3 _s3Client;
    private readonly string _bucketName;

    /// <summary>
    /// Initializes a new instance of the <see cref="S3DataLakeStorageService"/> class.
    /// </summary>
    /// <remarks>
    /// Reads configuration from "DataLake:S3" section. Requires "ServiceUrl", "AccessKey", "SecretKey", and "BucketName".
    /// </remarks>
    /// <param name="logger">Logger for diagnostic output.</param>
    /// <param name="configuration">Configuration root to read settings from.</param>
    /// <exception cref="ArgumentNullException">Thrown if dependencies are null.</exception>
    /// <exception cref="InvalidOperationException">Thrown if required S3 configuration values are missing.</exception>
    public S3DataLakeStorageService(ILogger<S3DataLakeStorageService> logger, IConfiguration configuration)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        // CONFIGURATION BINDING:
        // We manually extract keys to fail fast if critical settings are missing.
        // This prevents the service from starting up in a zombie state.
        var s3Config = configuration.GetSection("DataLake:S3");
        var serviceUrl = s3Config["ServiceUrl"];
        var accessKey = s3Config["AccessKey"];
        var secretKey = s3Config["SecretKey"];
        var bucketName = s3Config["BucketName"];

        if (string.IsNullOrEmpty(serviceUrl) || string.IsNullOrEmpty(accessKey) || string.IsNullOrEmpty(secretKey) || string.IsNullOrEmpty(bucketName))
        {
            throw new InvalidOperationException("S3 Data Lake storage is not fully configured. Please check the DataLake:S3 section in your settings for ServiceUrl, AccessKey, SecretKey, and BucketName.");
        }
        _bucketName = bucketName;

        var config = new AmazonS3Config
        {
            ServiceURL = serviceUrl,
            // S3 COMPATIBILITY:
            // ForcePathStyle is required for MinIO and some older S3-compatible storage implementations
            // where DNS buckets are not configured.
            ForcePathStyle = true
        };

        _s3Client = new AmazonS3Client(accessKey, secretKey, config);
    }

    /// <summary>
    /// Asynchronously uploads a batch of strings to the configured S3 bucket as a single object.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The batch is serialized as a Newline Delimited JSON (NDJSON/JSONL) file.
    /// </para>
    /// <para>
    /// Object naming convention: <c>yyyy-MM-dd-HH-mm-ss-{Guid}.jsonl</c>.
    /// This ensures temporal sorting and collision avoidance.
    /// </para>
    /// </remarks>
    /// <param name="batch">
    /// The collection of data strings to upload. If null or empty, the operation completes without action.
    /// </param>
    /// <param name="cancellationToken">
    /// Token to cancel the upload operation.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the upload is finished.
    /// </returns>
    /// <exception cref="AmazonS3Exception">
    /// Thrown if the S3 service rejects the request (e.g., auth error, bucket missing).
    /// </exception>
    /// <performance>
    /// Performs a single HTTP PUT request per batch.
    /// Large batches allocate memory for the entire string payload before sending.
    /// </performance>
    public async Task StoreBatchAsync(IEnumerable<string> batch, CancellationToken cancellationToken)
    {
        // PRE-CONDITION:
        // Fail gracefully on empty input to avoid creating empty files in storage.
        if (batch == null || !batch.Any())
        {
            _logger.LogInformation("Received an empty batch. No action taken.");
            return;
        }

        // NAMING STRATEGY:
        // Using high-precision timestamp for rudimentary partitioning/ordering.
        // GUID adds entropy to prevent collisions in high-concurrency scenarios.
        var fileName = $"{DateTime.UtcNow:yyyy-MM-dd-HH-mm-ss}-{Guid.NewGuid()}.jsonl";

        // ALLOCATION NOTE:
        // string.Join creates a single large string in memory.
        // For extremely large batches (>85KB LOH limit), this might induce GC pressure.
        // Consideration: Stream-based upload could be an optimization for V2.
        var request = new PutObjectRequest
        {
            BucketName = _bucketName,
            Key = fileName,
            ContentBody = string.Join(Environment.NewLine, batch),
            ContentType = "application/jsonl"
        };

        try
        {
            await _s3Client.PutObjectAsync(request, cancellationToken);
            _logger.LogInformation("Successfully wrote batch of {BatchSize} events to s3://{BucketName}/{Key}", batch.Count(), _bucketName, fileName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to write batch to s3://{BucketName}/{Key}", _bucketName, fileName);
            throw;
        }
    }
}
