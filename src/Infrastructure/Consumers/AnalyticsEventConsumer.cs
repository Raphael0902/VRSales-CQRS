using System.Text.Json;
using System.Text.Json.Serialization;

using MediatR;

using Microsoft.Extensions.Logging;

using StorIA.Core.Domain.Events;
using StorIA.Infrastructure.Analytics;

namespace StorIA.Infrastructure.Consumers;

/// <summary>
/// Subscribes to all domain events and streams them to the external Analytics platform (e.g., Kafka/Data Lake).
/// </summary>
/// <remarks>
/// <para>
/// <b>Role:</b>
/// Ensures that the Data Warehouse / Data Lake is eventually consistent with the operational database.
/// This implementation produces to a generic "All Events" topic, allowing downstream consumers to filter as needed.
/// </para>
/// </remarks>
public class AnalyticsEventConsumer : INotificationHandler<IDomainEvent>
{
    private const string AnalyticsTopic = "storia.analytics.events.all";
    private readonly IAnalyticsProducerService _producer;
    private readonly ILogger<AnalyticsEventConsumer> _logger;
    private readonly JsonSerializerOptions _jsonSerializerOptions;

    /// <summary>
    /// Initializes a new instance of the <see cref="AnalyticsEventConsumer"/>.
    /// </summary>
    public AnalyticsEventConsumer(IAnalyticsProducerService producer, ILogger<AnalyticsEventConsumer> logger)
    {
        _producer = producer;
        _logger = logger;
        _jsonSerializerOptions = new JsonSerializerOptions
        {
            // We use standard serialization. Downstream consumers are expected to handle schema evolution.
            WriteIndented = false,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };
    }

    /// <summary>
    /// Publishes the domain event to the Analytics Message Bus.
    /// </summary>
    public async Task Handle(IDomainEvent notification, CancellationToken cancellationToken)
    {
        var eventType = notification.GetType().Name;
        _logger.LogInformation("AnalyticsEventConsumer handling event: {EventType} ({EventId})", eventType, notification.EventId);

        try
        {
            // Wrap the event in an envelope to provide metadata for the consumer (polymorphic deserialization helper).
            var messageEnvelope = new
            {
                EventType = eventType,
                EventPayload = notification,
                Timestamp = DateTime.UtcNow
            };

            var eventJson = JsonSerializer.Serialize(messageEnvelope, _jsonSerializerOptions);

            await _producer.ProduceAsync(AnalyticsTopic, eventJson, cancellationToken);

            _logger.LogInformation("Successfully published {EventType} to Kafka topic {Topic}", eventType, AnalyticsTopic);
        }
        catch (JsonException jsonEx)
        {
            _logger.LogError(jsonEx, "Failed to serialize event {EventType} ({EventId}) to JSON.", eventType, notification.EventId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unexpected error occurred while publishing event {EventType} ({EventId}) to Kafka.", eventType, notification.EventId);
            // Re-throw to ensure the event is retried (if resiliency policy is configured) or moved to DLQ.
            throw;
        }
    }
}
