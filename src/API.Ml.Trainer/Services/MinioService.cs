using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Amazon.S3;
using Amazon.S3.Model;

namespace API.Ml.Trainer.Services
{
    /// <summary>
    /// Provides a concrete implementation of <see cref="IMinioService"/> using the AWS SDK for .NET.
    /// Handles S3-compatible object storage operations for the training data pipeline.
    /// </summary>
    /// <remarks>
    /// This service assumes that the underlying S3 client is properly configured with endpoint,
    /// credentials, and region information. It operates on a hardcoded bucket and file name
    /// specific to the fraud detection domain.
    /// </remarks>
    /// <threadsafety>
    /// This class is thread-safe as long as the injected <see cref="IAmazonS3"/> client is thread-safe.
    /// Instance state (bucket name, file name) is immutable.
    /// </threadsafety>
    public class MinioService : IMinioService
    {
        private readonly IAmazonS3 _s3Client;
        private readonly string _bucketName;
        private readonly string _trainingDataFileName;

        /// <summary>
        /// Initializes a new instance of the <see cref="MinioService"/> class.
        /// </summary>
        /// <param name="s3Client">
        /// The S3 client used to communicate with the storage service. Must not be null.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown if <paramref name="s3Client"/> is null.
        /// </exception>
        public MinioService(IAmazonS3 s3Client)
        {
            _s3Client = s3Client ?? throw new ArgumentNullException(nameof(s3Client));

            // CONFIGURATION:
            // Hardcoded values for the proof-of-concept. In a production environment,
            // these should be injected via IConfiguration or IOptions<T>.
            _bucketName = "analytics-events";
            _trainingDataFileName = "training_data.csv";
        }

        /// <inheritdoc />
        public async Task GenerateAndUploadDataAsync()
        {
            Console.WriteLine("Generating dummy training data...");

            // DATA GENERATION:
            // Creates a small, deterministic dataset to verify the ML pipeline mechanics.
            // Includes both fraudulent (IsFraud=true) and legitimate (IsFraud=false) examples.
            var data = new List<OrderData>
            {
                new OrderData { OrderAmount = 100, IsFraud = false },
                new OrderData { OrderAmount = 1500, IsFraud = true },
                new OrderData { OrderAmount = 50, IsFraud = false },
                new OrderData { OrderAmount = 2500, IsFraud = true },
                new OrderData { OrderAmount = 300, IsFraud = false },
                new OrderData { OrderAmount = 5000, IsFraud = true },
                new OrderData { OrderAmount = 75, IsFraud = false },
                new OrderData { OrderAmount = 800, IsFraud = false },
                new OrderData { OrderAmount = 1200, IsFraud = true },
                new OrderData { OrderAmount = 6000, IsFraud = true }
            };

            var csvBuilder = new StringBuilder();
            csvBuilder.AppendLine("OrderAmount,IsFraud");
            foreach (var record in data)
            {
                // FORMATTING:
                // Use InvariantCulture to ensure decimal points are used instead of commas,
                // which is critical for CSV parsing reliability across locales.
                csvBuilder.AppendLine($"{record.OrderAmount.ToString(CultureInfo.InvariantCulture)},{(record.IsFraud ? "1" : "0")}");
            }

            Console.WriteLine($"Uploading dummy data to bucket '{_bucketName}/{_trainingDataFileName}'...");

            // UPLOAD:
            // Overwrites the existing object if it exists.
            // PutObjectAsync handles the stream/content upload transparently.
            await _s3Client.PutObjectAsync(new PutObjectRequest
            {
                BucketName = _bucketName,
                Key = _trainingDataFileName,
                ContentBody = csvBuilder.ToString()
            });
        }

        /// <inheritdoc />
        public async Task<string> DownloadTrainingDataAsync()
        {
            // FILE IO:
            // Creates a temporary file in the system's temp directory.
            // This avoids concurrency issues with fixed filenames and handles permissions automatically.
            var tempFilePath = Path.GetTempFileName();

            var getObjectRequest = new GetObjectRequest
            {
                BucketName = _bucketName,
                Key = _trainingDataFileName
            };

            // NETWORK I/O:
            // The response object wraps a network stream. The 'using' block ensures
            // the connection is closed immediately after the download completes.
            using (var response = await _s3Client.GetObjectAsync(getObjectRequest))
            {
                await response.WriteResponseStreamToFileAsync(tempFilePath, false, CancellationToken.None);
            }

            return tempFilePath;
        }
    }
}
