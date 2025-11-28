using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace StorIA.DataLake.Sink.Abstractions;

/// <summary>
/// Defines the contract for persisting data batches to the Data Lake storage.
/// </summary>
/// <remarks>
/// Implementations are responsible for the specific storage protocol (e.g., S3, Azure Blob, Local Disk).
/// This service is designed to be used in high-throughput ingestion scenarios.
/// </remarks>
/// <design>
/// Abstraction allows switching storage providers (e.g., from MinIO to AWS S3) without changing the ingestion worker.
/// </design>
public interface IDataLakeStorageService
{
    /// <summary>
    /// Asynchronously stores a batch of raw data records into the data lake.
    /// </summary>
    /// <remarks>
    /// The implementation should ensure atomicity of the batch write if possible, or handle partial failures according to the storage capabilities.
    /// Order of records within the batch is generally preserved but depends on the underlying storage format (e.g., line-delimited JSON).
    /// </remarks>
    /// <param name="batch">
    /// The collection of raw data strings to be stored.
    /// Must not be null or empty.
    /// </param>
    /// <param name="cancellationToken">
    /// Token to monitor for cancellation requests.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> representing the asynchronous operation.
    /// </returns>
    /// <exception cref="System.ArgumentNullException">
    /// Thrown when <paramref name="batch"/> is null.
    /// </exception>
    /// <exception cref="System.OperationCanceledException">
    /// Thrown if the operation is canceled via the <paramref name="cancellationToken"/>.
    /// </exception>
    /// <exception cref="System.Exception">
    /// Implementations may throw storage-specific exceptions (e.g., AmazonS3Exception, IOException) on failure.
    /// </exception>
    /// <threadsafety>
    /// Implementations must be thread-safe to allow concurrent batch uploads if required by the consumer strategy.
    /// </threadsafety>
    Task StoreBatchAsync(IEnumerable<string> batch, CancellationToken cancellationToken);
}
