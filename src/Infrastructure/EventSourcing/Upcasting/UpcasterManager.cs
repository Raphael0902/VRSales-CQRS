using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

using StorIA.Core.Domain.Attributes;
using StorIA.Core.Domain.Events;

namespace StorIA.Infrastructure.EventSourcing.Upcasting
{
    /// <summary>
    /// Orchestrates the discovery and execution of event upcasters.
    /// Handles the evolution of event schemas by transforming older event versions into the latest structure at runtime.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Design:</b>
    /// Uses reflection to auto-discover all <see cref="IUpcaster"/> implementations in the app domain.
    /// Upcasters are chained: v1->v2, v2->v3, etc., allowing an event to traverse multiple schema generations.
    /// </para>
    /// </remarks>
    public class UpcasterManager
    {
        // Map: EventTypeName -> (Version -> Upcaster)
        private readonly Dictionary<string, SortedList<int, IUpcaster>> _upcasters = new Dictionary<string, SortedList<int, IUpcaster>>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpcasterManager"/> and registers available upcasters.
        /// </summary>
        public UpcasterManager()
        {
            // Auto-discovery
            var upcasterTypes = AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(a => a.GetTypes())
                .Where(t => typeof(IUpcaster).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);

            foreach (var type in upcasterTypes)
            {
                if (Activator.CreateInstance(type) is IUpcaster upcaster)
                {
                    if (!_upcasters.ContainsKey(upcaster.EventTypeName))
                    {
                        _upcasters[upcaster.EventTypeName] = new SortedList<int, IUpcaster>();
                    }
                    // Register by 'FromVersion' to create an ordered chain
                    _upcasters[upcaster.EventTypeName].Add(upcaster.FromVersion, upcaster);
                }
            }
        }

        /// <summary>
        /// Transforms a potentially obsolete domain event into its latest version.
        /// </summary>
        /// <param name="domainEvent">The event object (possibly an older version instance).</param>
        /// <returns>The upcasted event.</returns>
        public IDomainEvent Upcast(IDomainEvent domainEvent)
        {
            var eventType = domainEvent.GetType();
            var eventVersionAttribute = eventType.GetCustomAttribute<EventVersionAttribute>();
            var eventVersion = eventVersionAttribute?.Version ?? 1;

            // Normalize name to base event type (e.g., SalesOrderCreated_v1 -> SalesOrderCreated)
            var eventTypeName = eventType.Name.Split('_')[0];

            if (_upcasters.TryGetValue(eventTypeName, out var eventUpcasters))
            {
                // Iterate through the chain of upcasters
                foreach (var upcaster in eventUpcasters.Values)
                {
                    if (upcaster.FromVersion == eventVersion)
                    {
                        // Apply transformation
                        domainEvent = upcaster.Upcast(domainEvent);
                        // Update local version tracker to continue the chain if needed
                        eventVersion = upcaster.ToVersion;
                    }
                }
            }
            return domainEvent;
        }
    }
}
