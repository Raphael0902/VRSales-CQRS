using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

using Azure.Storage.Blobs;

using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Events;

namespace StorIA.Infrastructure.Services
{
    /// <summary>
    /// Implements <see cref="IEventArchiver"/> using Azure Blob Storage as the cold storage backend.
    /// Provides compression and organized storage for long-term retention of domain events.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Data Organization:</b>
    /// Events are grouped by Aggregate ID. Each aggregate has a corresponding blob file named `{AggregateId}.json.gz`.
    /// </para>
    /// <para>
    /// <b>Compression:</b>
    /// Uses GZip compression to minimize storage costs and network transfer time.
    /// </para>
    /// </remarks>
    public class AzureBlobEventArchiver : IEventArchiver
    {
        private readonly BlobServiceClient _blobServiceClient;
        private const string ContainerName = "event-archive";

        /// <summary>
        /// Initializes a new instance of the <see cref="AzureBlobEventArchiver"/>.
        /// </summary>
        /// <param name="connectionString">The Azure Storage connection string.</param>
        public AzureBlobEventArchiver(string connectionString)
        {
            _blobServiceClient = new BlobServiceClient(connectionString);
        }

        /// <summary>
        /// Archives a batch of events to blob storage.
        /// </summary>
        /// <param name="events">The collection of stored events to archive.</param>
        /// <returns>A task representing the async operation.</returns>
        /// <performance>
        /// Performs a read-merge-write operation for each aggregate.
        /// Warning: This is not atomic and has potential race conditions if multiple writers target the same aggregate concurrently.
        /// Designed for single-threaded background worker execution.
        /// </performance>
        public async Task ArchiveEventsAsync(IEnumerable<StoredEvent> events)
        {
            var containerClient = _blobServiceClient.GetBlobContainerClient(ContainerName);
            await containerClient.CreateIfNotExistsAsync();

            foreach (var eventGroup in events.GroupBy(e => e.AggregateId))
            {
                var aggregateId = eventGroup.Key;
                var blobClient = containerClient.GetBlobClient($"{aggregateId}.json.gz");

                List<StoredEvent> allEvents = new List<StoredEvent>();

                // Read existing archive if present (Merge pattern)
                if (await blobClient.ExistsAsync())
                {
                    var downloadResult = await blobClient.DownloadAsync();
                    await using var memoryStream = new MemoryStream();
                    await downloadResult.Value.Content.CopyToAsync(memoryStream);
                    memoryStream.Position = 0;

                    await using var gzipStream = new System.IO.Compression.GZipStream(memoryStream, System.IO.Compression.CompressionMode.Decompress);
                    allEvents = await JsonSerializer.DeserializeAsync<List<StoredEvent>>(gzipStream) ?? new List<StoredEvent>();
                }

                allEvents.AddRange(eventGroup);

                // Write back compressed
                await using var uploadStream = new MemoryStream();
                await using (var gzipStream = new System.IO.Compression.GZipStream(uploadStream, System.IO.Compression.CompressionMode.Compress, true))
                {
                    await JsonSerializer.SerializeAsync(gzipStream, allEvents.OrderBy(e => e.Version));
                }
                uploadStream.Position = 0;
                await blobClient.UploadAsync(uploadStream, true); // Overwrite
            }
        }

        /// <summary>
        /// Retrieves all archived events for a specific aggregate.
        /// </summary>
        /// <param name="aggregateId">The unique identifier of the aggregate.</param>
        /// <returns>A collection of deserialized events.</returns>
        public async Task<IEnumerable<StoredEvent>> GetArchivedEventsAsync(Guid aggregateId)
        {
            var containerClient = _blobServiceClient.GetBlobContainerClient(ContainerName);
            var blobClient = containerClient.GetBlobClient($"{aggregateId}.json.gz");

            if (!await blobClient.ExistsAsync())
            {
                return Enumerable.Empty<StoredEvent>();
            }

            var downloadResult = await blobClient.DownloadAsync();
            await using var memoryStream = new MemoryStream();
            await downloadResult.Value.Content.CopyToAsync(memoryStream);
            memoryStream.Position = 0;

            await using var gzipStream = new System.IO.Compression.GZipStream(memoryStream, System.IO.Compression.CompressionMode.Decompress);
            return await JsonSerializer.DeserializeAsync<List<StoredEvent>>(gzipStream) ?? new List<StoredEvent>();
        }
    }
}
