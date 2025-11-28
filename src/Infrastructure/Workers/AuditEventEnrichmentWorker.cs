using System;
using System.Text.Json;
using System.Threading.Tasks;

using MassTransit;

using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

using StorIA.Core.Application.Common.Interfaces;
using StorIA.Core.Application.DTOs.Audit;
using StorIA.Core.Domain.Events;

namespace StorIA.Infrastructure.Workers
{
    /// <summary>
    /// Consumes raw audit events, enriches them with additional context,
    /// and publishes them for final ingestion.
    /// </summary>
    public class AuditEventEnrichmentWorker : IConsumer<AuditEvent>
    {
        private readonly IPublishEndpoint _publishEndpoint;
        private readonly ILogger<AuditEventEnrichmentWorker> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuditEventEnrichmentWorker(
            IPublishEndpoint publishEndpoint,
            ILogger<AuditEventEnrichmentWorker> logger,
            IHttpContextAccessor httpContextAccessor)
        {
            _publishEndpoint = publishEndpoint;
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task Consume(ConsumeContext<AuditEvent> context)
        {
            var rawEvent = context.Message;
            var domainEvent = rawEvent.DomainEvent;

            var httpContext = _httpContextAccessor.HttpContext;

            var userIdClaim = rawEvent.Principal?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            var userId = userIdClaim != null ? Guid.Parse(userIdClaim.Value) : (Guid?)null;

            var enrichedEvent = new EnrichedAuditEvent
            {
                EventId = domainEvent.EventId,
                EventType = domainEvent.GetType().Name,
                EventBody = JsonSerializer.Serialize(domainEvent),
                OccurredOn = domainEvent.OccurredOn,
                UserId = userId,
                UserClaims = rawEvent.Principal?.Claims ?? Enumerable.Empty<System.Security.Claims.Claim>(),
                IpAddress = httpContext?.Connection?.RemoteIpAddress?.ToString() ?? "N/A",
                UserAgent = httpContext?.Request?.Headers["User-Agent"].ToString() ?? string.Empty,
                CorrelationId = context.CorrelationId ?? Guid.NewGuid()
            };

            _logger.LogInformation("Enriching audit event {EventId} of type {EventType}", enrichedEvent.EventId, enrichedEvent.EventType);

            await _publishEndpoint.Publish(enrichedEvent);
        }
    }
}
