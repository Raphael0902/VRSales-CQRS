using System.Collections.Generic;
using System.Linq;

using Storia.Analytics.Processor.Abstractions;

namespace Storia.Analytics.Processor.Services
{
    /// <summary>
    /// Registry for managing and resolving event transformation strategies.
    /// Acts as the central dispatcher, allowing the processor to find the correct logic for a given event type.
    /// </summary>
    /// <remarks>
    /// This class scans all registered <see cref="IEventTransformationStrategy"/> implementations at startup
    /// and indexes them by their <see cref="IEventTransformationStrategy.EventType"/> for O(1) lookup.
    /// </remarks>
    /// <threadsafety>
    /// The registry is immutable after construction, making it inherently thread-safe for concurrent lookups.
    /// </threadsafety>
    public class TransformationStrategyRegistry
    {
        private readonly IDictionary<string, IEventTransformationStrategy> _strategies;

        /// <summary>
        /// Initializes a new instance of the <see cref="TransformationStrategyRegistry"/> class.
        /// </summary>
        /// <param name="strategies">
        /// The collection of all available transformation strategies injected by the DI container.
        /// Pre-condition: Must not be null.
        /// </param>
        public TransformationStrategyRegistry(IEnumerable<IEventTransformationStrategy> strategies)
        {
            // Internal rationale: ToDictionary throws if keys are duplicated, which is desired behavior here.
            // Two strategies cannot claim the same EventType.
            _strategies = strategies.ToDictionary(s => s.EventType);
        }

        /// <summary>
        /// Retrieves the transformation strategy associated with a specific event type.
        /// </summary>
        /// <param name="eventType">
        /// The unique identifier of the event type (e.g., "OrderCreated").
        /// </param>
        /// <returns>
        /// The matching <see cref="IEventTransformationStrategy"/> if found; otherwise, <c>null</c>.
        /// </returns>
        /// <performance>
        /// O(1) dictionary lookup.
        /// </performance>
        public virtual IEventTransformationStrategy? GetStrategy(string eventType)
        {
            _strategies.TryGetValue(eventType, out var strategy);
            return strategy;
        }
    }
}
