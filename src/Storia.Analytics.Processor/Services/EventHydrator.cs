using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.Extensions.Logging;

using Storia.Analytics.Processor.Models;

namespace Storia.Analytics.Processor.Services;

/// <summary>
/// A core service responsible for the "Transform" phase of the ETL pipeline.
/// It converts raw event envelopes from the message bus into structured, analytical models.
/// </summary>
/// <remarks>
/// The hydrator performs two main tasks:
/// 1. Extracts metadata to create a <see cref="RawEventDto"/> for the Data Lake.
/// 2. Delegates payload transformation to a specific <see cref="Abstractions.IEventTransformationStrategy"/> to produce dimensional facts.
/// </remarks>
/// <threadsafety>
/// This class is stateless and thread-safe.
/// </threadsafety>
public class EventHydrator
{
    private readonly ILogger<EventHydrator> _logger;
    private readonly TransformationStrategyRegistry _registry;

    /// <summary>
    /// Initializes a new instance of the <see cref="EventHydrator"/> class.
    /// </summary>
    /// <param name="logger">The logger for diagnostic messages.</param>
    /// <param name="registry">The registry used to lookup transformation strategies.</param>
    /// <exception cref="ArgumentNullException">Thrown if any dependency is null.</exception>
    public EventHydrator(ILogger<EventHydrator> logger, TransformationStrategyRegistry registry)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _registry = registry ?? throw new ArgumentNullException(nameof(registry));
    }

    /// <summary>
    /// Processes a batch of event envelopes, splitting them into raw storage records and specific analytical facts.
    /// </summary>
    /// <param name="envelopes">
    /// The collection of <see cref="AnalyticsEventEnvelope"/> to process.
    /// Pre-condition: Must not be null.
    /// </param>
    /// <returns>
    /// A tuple containing:
    /// - <c>Sales</c>: A list of <see cref="FactSale"/> records derived from the events.
    /// - <c>RawEvents</c>: A list of <see cref="RawEventDto"/> records for all valid inputs.
    /// </returns>
    /// <remarks>
    /// This method employs a "best-effort" approach. Individual event failures (e.g., malformed JSON)
    /// are logged and skipped, ensuring the rest of the batch is processed.
    /// </remarks>
    /// <performance>
    /// Iterates through the batch once. JSON parsing happens lazily within the strategies.
    /// </performance>
    public virtual (List<FactSale> Sales, List<RawEventDto> RawEvents) HydrateBatch(IEnumerable<AnalyticsEventEnvelope> envelopes)
    {
        var sales = new List<FactSale>();
        var rawEvents = new List<RawEventDto>();

        // HOT-PATH: Avoid LINQ overhead for the main loop to reduce allocations.
        foreach (var envelope in envelopes)
        {
            try
            {
                // 1. Raw Data Extraction
                // Always transform to the raw event DTO for storage in the raw table (Data Lake foundation).
                // Uses TryGetPropertyValue to avoid exceptions on missing keys.
                if (envelope.EventPayload.TryGetPropertyValue("EventId", out var eventIdNode) && eventIdNode is not null &&
                    envelope.EventPayload.TryGetPropertyValue("OccurredOn", out var occurredOnNode) && occurredOnNode is not null)
                {
                    rawEvents.Add(new RawEventDto
                    {
                        EventId = eventIdNode.GetValue<Guid>(),
                        EventType = envelope.EventType,
                        OccurredOn = occurredOnNode.GetValue<DateTime>(),
                        RawEventPayload = envelope.EventPayload.ToJsonString()
                    });
                }
                else
                {
                    _logger.LogWarning("Event payload for event type {EventType} is missing required fields (EventId, OccurredOn). Cannot process for raw storage.", envelope.EventType);
                }

                // 2. Structured Transformation
                // Delegate to the specific strategy if one exists for this event type.
                var strategy = _registry.GetStrategy(envelope.EventType);
                if (strategy != null)
                {
                    var transformedObjects = strategy.Transform(envelope.EventPayload);
                    foreach (var transformedObject in transformedObjects)
                    {
                        // Pattern matching is used here to route the result to the correct collection.
                        // Ideally, this could be more generic, but explicit handling provides type safety for now.
                        if (transformedObject is FactSale sale)
                        {
                            sales.Add(sale);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Catch-all to prevent one bad apple from failing the entire batch.
                _logger.LogError(ex, "Failed to hydrate event of type {EventType}. It will be skipped in the structured transformation but may still be logged in the raw table if basic fields were present.", envelope.EventType);
            }
        }

        return (sales, rawEvents);
    }
}
