using System;
using System.Threading;
using System.Threading.Tasks;

using MediatR;

using Microsoft.Extensions.Logging;

using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Events;

namespace StorIA.Infrastructure.Projections;

/// <summary>
/// Represents the standardized envelope for events sent to the analytics bus.
/// This ensures a consistent message structure for consumers in the analytics plane.
/// </summary>
/// <param name="EventType">The CLR type name of the domain event.</param>
/// <param name="EventPayload">The actual domain event object.</param>
/// <param name="EnqueuedAt">The UTC timestamp when the event was enqueued for analytics processing.</param>
public record AnalyticsEventEnvelope(string EventType, IDomainEvent EventPayload, DateTime EnqueuedAt);

/// <summary>
/// A specialized MediatR notification handler that acts as a projector,
/// capturing all domain events and publishing them to the analytics event bus.
/// This is a core component of the decoupled analytics plane.
/// </summary>
public class AnalyticsProjector : INotificationHandler<IDomainEvent>
{
    private const string AnalyticsTopic = "storia.analytics.events.all";

    private readonly ILogger<AnalyticsProjector> _logger;
    private readonly IAnalyticsEventBus _analyticsEventBus;

    /// <summary>
    /// Initializes a new instance of the <see cref="AnalyticsProjector"/>.
    /// </summary>
    public AnalyticsProjector(ILogger<AnalyticsProjector> logger, IAnalyticsEventBus analyticsEventBus)
    {
        _logger = logger;
        _analyticsEventBus = analyticsEventBus;
    }

    /// <summary>
    /// Handles the domain event notification from MediatR.
    /// </summary>
    /// <param name="notification">The domain event that occurred.</param>
    /// <param name="cancellationToken">A token to observe for cancellation requests.</param>
    /// <returns>A task representing the completion of the asynchronous operation.</returns>
    public async Task Handle(IDomainEvent notification, CancellationToken cancellationToken)
    {
        var eventType = notification.GetType().Name;
        _logger.LogInformation("Projecting event {EventId} of type {EventType} to the analytics bus.", notification.EventId, eventType);

        try
        {
            var envelope = new AnalyticsEventEnvelope(
                EventType: eventType,
                EventPayload: notification,
                EnqueuedAt: DateTime.UtcNow
            );

            // This call is fire-and-forget by design to not block the main transaction.
            await _analyticsEventBus.PublishAsync(AnalyticsTopic, envelope);
        }
        catch (Exception ex)
        {
            // Swallow exceptions here to protect the main transaction from analytics failures.
            _logger.LogCritical(ex, "A critical error occurred while projecting event {EventId} to the analytics bus.", notification.EventId);
        }
    }
}
