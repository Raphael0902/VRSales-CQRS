using System.Threading.Tasks;

using StorIA.Core.Application.Interfaces;
using StorIA.Core.Application.Interfaces.Events;
using StorIA.Core.Domain.Events;

namespace StorIA.Infrastructure.MessageBrokers
{
    /// <summary>
    /// Implements the <see cref="IEventBus"/> interface to distribute application events
    /// using an underlying <see cref="IMessageBroker"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This adapter enforces the standard routing pattern for the domain:
    /// <list type="bullet">
    /// <item><b>Exchange:</b> "storia.events"</item>
    /// <item><b>Routing Key:</b> The name of the event type (e.g., "OrderCreatedEvent").</item>
    /// </list>
    /// </para>
    /// </remarks>
    public class DistributedEventBus : IEventBus
    {
        private readonly IMessageBroker _messageBroker;

        // Define the standard topic exchange for all domain events.
        private const string ExchangeName = "storia.events";

        /// <summary>
        /// Initializes a new instance of the <see cref="DistributedEventBus"/>.
        /// </summary>
        /// <param name="messageBroker">The message broker implementation (e.g., RabbitMQ, InMemory).</param>
        public DistributedEventBus(IMessageBroker messageBroker)
        {
            _messageBroker = messageBroker;
        }

        /// <summary>
        /// Publishes an event to the distributed bus.
        /// </summary>
        /// <typeparam name="T">The type of the event, which must reference a class.</typeparam>
        /// <param name="message">The event payload.</param>
        /// <returns>A task representing the async publish operation.</returns>
        /// <remarks>
        /// The routing key is automatically derived from <c>typeof(T).Name</c>.
        /// This ensures consistent topic matching for consumers.
        /// </remarks>
        public async Task PublishAsync<T>(T message) where T : class
        {
            var routingKey = message.GetType().Name;

            // Publish to a topic exchange. Consumers can subscribe to specific event types via this key.
            await _messageBroker.PublishAsync(message, ExchangeName, routingKey);
        }
    }
}
