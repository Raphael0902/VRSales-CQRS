using System;
using System.Threading.Tasks;

using MassTransit;

using Microsoft.Extensions.Logging;

using Nest;

using StorIA.Core.Application.DTOs.Audit;

namespace StorIA.Infrastructure.Workers
{
    /// <summary>
    /// Consumes enriched audit events and persists them to the final audit data store (Elasticsearch).
    /// This is the final step in the audit trail pipeline.
    /// </summary>
    public class AuditLogIngestionWorker : IConsumer<EnrichedAuditEvent>
    {
        private readonly IElasticClient _elasticClient;
        private readonly ILogger<AuditLogIngestionWorker> _logger;

        public AuditLogIngestionWorker(
            IElasticClient elasticClient,
            ILogger<AuditLogIngestionWorker> logger)
        {
            _elasticClient = elasticClient;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<EnrichedAuditEvent> context)
        {
            var enrichedEvent = context.Message;

            // The EnrichedAuditEvent is already the document we want to store.
            // We just need to index it in Elasticsearch.
            var response = await _elasticClient.IndexDocumentAsync(enrichedEvent);

            if (!response.IsValid)
            {
                _logger.LogError(response.OriginalException, "Failed to ingest audit event {EventId} into Elasticsearch. Reason: {Reason}", enrichedEvent.EventId, response.ServerError?.Error?.Reason);
                // Depending on the desired reliability, you might throw an exception to trigger a retry.
                throw new InvalidOperationException("Failed to index audit log.", response.OriginalException);
            }

            _logger.LogInformation("Successfully ingested audit event {EventId} of type {EventType}", enrichedEvent.EventId, enrichedEvent.EventType);
        }
    }
}
