using System;
using System.Text.Json.Nodes;

namespace Storia.Analytics.Processor.Models;

/// <summary>
/// Represents the standardized message envelope for all events consumed from the analytics message bus (e.g., Kafka).
/// Acts as the Data Transfer Object (DTO) for the ingestion layer.
/// </summary>
/// <remarks>
/// This record matches the contract produced by the main API's Analytics Projector.
/// The design uses <see cref="JsonObject"/> for the payload to allow late-binding deserialization,
/// enabling the processor to route events based on <see cref="EventType"/> before parsing the full body.
/// </remarks>
/// <param name="EventType">
/// The specific domain event type identifier (e.g., "OrderCreated").
/// Used by the <see cref="Services.TransformationStrategyRegistry"/> to select the correct handler.
/// </param>
/// <param name="EventPayload">
/// The raw JSON structure of the domain event.
/// Contains all business data required for transformation.
/// </param>
/// <param name="EnqueuedAt">
/// The UTC timestamp when the event was published to the message bus.
/// Used to calculate ingestion lag.
/// </param>
public record AnalyticsEventEnvelope(
    string EventType,
    JsonObject EventPayload,
    DateTime EnqueuedAt
);
