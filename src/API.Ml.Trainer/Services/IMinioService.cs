using System.Threading.Tasks;

namespace API.Ml.Trainer.Services
{
    /// <summary>
    /// Defines the contract for interacting with MinIO (or any S3-compatible object storage).
    /// Responsible for managing the lifecycle of training datasets, including generation,
    /// upload, and retrieval.
    /// </summary>
    public interface IMinioService
    {
        /// <summary>
        /// Generates a synthetic dataset for fraud detection and uploads it to the configured storage bucket.
        /// </summary>
        /// <remarks>
        /// This method is intended for development/testing environments to ensure a baseline dataset exists.
        /// It creates a CSV payload with dummy order data and persists it using the S3 protocol.
        /// </remarks>
        /// <returns>
        /// A <see cref="Task"/> representing the asynchronous operation of generating and uploading the data.
        /// </returns>
        /// <exception cref="Amazon.S3.AmazonS3Exception">
        /// Thrown when the interaction with the S3 service fails (e.g., bucket not found, permission denied).
        /// </exception>
        /// <exception cref="System.Net.WebException">
        /// Thrown when there is a network connectivity issue with the S3 endpoint.
        /// </exception>
        Task GenerateAndUploadDataAsync();

        /// <summary>
        /// Downloads the training dataset from the configured storage bucket to a local temporary file.
        /// </summary>
        /// <remarks>
        /// The caller is responsible for cleaning up the temporary file after use.
        /// </remarks>
        /// <returns>
        /// A <see cref="Task{TResult}"/> that returns the full file path of the downloaded dataset.
        /// </returns>
        /// <exception cref="Amazon.S3.AmazonS3Exception">
        /// Thrown if the specified key does not exist or the bucket is inaccessible.
        /// </exception>
        /// <exception cref="System.IO.IOException">
        /// Thrown if the temporary file cannot be created or written to.
        /// </exception>
        Task<string> DownloadTrainingDataAsync();
    }
}
