using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Events;

namespace StorIA.Infrastructure.Services
{
    /// <summary>
    /// Implements <see cref="IEventArchiver"/> using the local file system.
    /// Useful for on-premise deployments or development environments where cloud storage is not available.
    /// </summary>
    public class FileBlobEventArchiver : IEventArchiver
    {
        private const string ColdStoragePath = "./coldstorage";

        /// <summary>
        /// Initializes a new instance of the <see cref="FileBlobEventArchiver"/>.
        /// Creates the storage directory if it does not exist.
        /// </summary>
        public FileBlobEventArchiver()
        {
            Directory.CreateDirectory(ColdStoragePath);
        }

        /// <summary>
        /// Archives events to local compressed JSON files.
        /// </summary>
        /// <param name="events">Events to archive.</param>
        public async Task ArchiveEventsAsync(IEnumerable<StoredEvent> events)
        {
            foreach (var eventGroup in events.GroupBy(e => e.AggregateId))
            {
                var aggregateId = eventGroup.Key;
                var filePath = Path.Combine(ColdStoragePath, $"{aggregateId}.json.gz");

                List<StoredEvent> existingEvents = new List<StoredEvent>();
                if (File.Exists(filePath))
                {
                    await using var readStream = File.OpenRead(filePath);
                    await using var readGzipStream = new System.IO.Compression.GZipStream(readStream, System.IO.Compression.CompressionMode.Decompress);
                    existingEvents = await JsonSerializer.DeserializeAsync<List<StoredEvent>>(readGzipStream) ?? new List<StoredEvent>();
                }

                existingEvents.AddRange(eventGroup);

                await using var writeStream = File.Create(filePath);
                await using var writeGzipStream = new System.IO.Compression.GZipStream(writeStream, System.IO.Compression.CompressionMode.Compress);
                await JsonSerializer.SerializeAsync(writeGzipStream, existingEvents.OrderBy(e => e.Version));
            }
        }

        /// <summary>
        /// Retrieves archived events from the local file system.
        /// </summary>
        /// <param name="aggregateId">The ID of the aggregate.</param>
        /// <returns>The collection of events.</returns>
        public async Task<IEnumerable<StoredEvent>> GetArchivedEventsAsync(Guid aggregateId)
        {
            var filePath = Path.Combine(ColdStoragePath, $"{aggregateId}.json.gz");
            if (!File.Exists(filePath))
            {
                return Enumerable.Empty<StoredEvent>();
            }

            await using var fileStream = File.OpenRead(filePath);
            await using var gzipStream = new System.IO.Compression.GZipStream(fileStream, System.IO.Compression.CompressionMode.Decompress);
            return await JsonSerializer.DeserializeAsync<List<StoredEvent>>(gzipStream) ?? new List<StoredEvent>();
        }
    }
}
