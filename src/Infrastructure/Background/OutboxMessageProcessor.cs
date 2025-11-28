using System.Text.Json;

using Medallion.Threading;

using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using StorIA.Core.Application.Interfaces.Events;
using StorIA.Core.Domain.Entities;
using StorIA.Core.Domain.Events;
using StorIA.Infrastructure.Persistence.EntityFrameworkCore;

namespace StorIA.Infrastructure.Background
{
    /// <summary>
    /// Background service implementing the "Transactional Outbox" pattern.
    /// Ensures reliable delivery of domain events to the message broker, even if the application crashes immediately after a transaction commit.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Pattern:</b>
    /// 1. Business logic transaction commits changes to Aggregate AND an <see cref="OutboxMessage"/>.
    /// 2. This worker polls the `OutboxMessages` table for pending records.
    /// 3. It publishes the event to the <see cref="IEventBus"/>.
    /// 4. Upon success, marks the message as processed.
    /// </para>
    /// <para>
    /// <b>Guarantees:</b>
    /// At-least-once delivery. Consumers must be idempotent.
    /// </para>
    /// </remarks>
    public class OutboxMessageProcessor : BackgroundService
    {
        private readonly ILogger<OutboxMessageProcessor> _logger;
        private readonly IServiceProvider _serviceProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="OutboxMessageProcessor"/>.
        /// </summary>
        public OutboxMessageProcessor(ILogger<OutboxMessageProcessor> logger, IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        /// <summary>
        /// Polling loop.
        /// </summary>
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await ProcessOutboxMessagesAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Unexpected error in the outbox processor.");
                }

                // Polling interval (could be configurable)
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }

        private async Task ProcessOutboxMessagesAsync(CancellationToken stoppingToken)
        {
            using var scope = _serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var eventBus = scope.ServiceProvider.GetRequiredService<IEventBus>();

            // Fetch pending messages.
            // Ordering by OccurredOnUtc preserves causal ordering.
            var messages = await dbContext.OutboxMessages
                .Where(m => m.ProcessedOnUtc == null && m.Error == null)
                .OrderBy(m => m.OccurredOnUtc)
                .Take(20)
                .ToListAsync(stoppingToken);

            foreach (var message in messages)
            {
                try
                {
                    // Reflection-based Type loading.
                    // Assumes the assembly is loaded in the current AppDomain.
                    var eventType = Type.GetType(message.EventType);
                    if (eventType is null)
                    {
                        _logger.LogWarning("Unknown event type: {EventType}", message.EventType);
                        message.MarkAsFailed("Unknown event type");
                        continue;
                    }

                    var domainEvent = JsonSerializer.Deserialize(message.Content, eventType) as IDomainEvent;
                    if (domainEvent is null)
                    {
                        _logger.LogWarning("Failed to deserialize event ID: {MessageId}", message.Id);
                        message.MarkAsFailed("Deserialization failure");
                        continue;
                    }

                    // Publish to broker
                    await eventBus.PublishAsync<IDomainEvent>(domainEvent);

                    message.MarkAsProcessed(DateTime.UtcNow);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to process outbox message {MessageId}", message.Id);
                    // Mark as failed to prevent infinite retry loops on poison messages.
                    // A separate mechanism should handle retry or manual intervention.
                    message.MarkAsFailed(ex.Message);
                }
            }

            if (messages.Any())
            {
                await dbContext.SaveChangesAsync(stoppingToken);
            }
        }
    }
}
