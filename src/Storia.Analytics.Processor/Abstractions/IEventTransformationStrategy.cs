using System.Collections.Generic;
using System.Text.Json.Nodes;

namespace Storia.Analytics.Processor.Abstractions
{
    /// <summary>
    /// Defines a strategy for transforming raw domain events into analytical facts or structured read models.
    /// This interface follows the Strategy Pattern to decouple specific transformation logic from the ingestion pipeline.
    /// </summary>
    /// <remarks>
    /// Implementations of this interface are expected to be stateless and thread-safe.
    /// The processor uses the <see cref="EventType"/> property to route incoming events to the correct strategy.
    /// </remarks>
    /// <design>
    /// Designed to support the Open/Closed Principle, allowing new event types to be handled by adding new
    /// strategies without modifying the core processing engine.
    /// </design>
    public interface IEventTransformationStrategy
    {
        /// <summary>
        /// Gets the unique event type identifier that this strategy is responsible for handling.
        /// This must match the `EventType` field in the incoming event envelope.
        /// </summary>
        /// <value>
        /// A non-null, non-empty string representing the event name (e.g., "OrderCreated", "EmployeeHired").
        /// Invariants: Case-sensitive matching is typically applied.
        /// </value>
        string EventType { get; }

        /// <summary>
        /// Transforms the raw event payload into a collection of analytical models (facts or dimensions).
        /// </summary>
        /// <param name="payload">
        /// The JSON object containing the specific data of the domain event.
        /// Pre-condition: Must not be null.
        /// </param>
        /// <returns>
        /// An enumerable collection of transformed objects ready for persistence.
        /// Returns an empty collection if the event results in no analytical artifacts.
        /// The returned objects must be POCOs compatible with the target data warehouse schema.
        /// </returns>
        /// <exception cref="System.ArgumentNullException">Thrown if <paramref name="payload"/> is null.</exception>
        /// <exception cref="System.FormatException">Thrown if the payload structure does not match the expected schema for the event type.</exception>
        /// <performance>
        /// This method is on the hot-path of the ingestion pipeline. Implementations should minimize allocations
        /// and avoid I/O operations. Complex transformations should be CPU-bound.
        /// </performance>
        IEnumerable<object> Transform(JsonObject payload);
    }
}
