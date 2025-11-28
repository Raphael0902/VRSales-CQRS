using System;
using System.Threading;
using System.Threading.Tasks;

using MassTransit;

using StorIA.Core.Application.Interfaces;

namespace StorIA.Infrastructure.Messaging.MassTransit
{
    /// <summary>
    /// Implementation of <see cref="IMessageBroker"/> that delegates to MassTransit.
    /// Used for robust, transport-agnostic message publishing.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Design:</b>
    /// This adapter simplifies the interaction with MassTransit for the rest of the application.
    /// While MassTransit handles topology (Exchanges, Queues) automatically, this class adheres to
    /// the domain's <see cref="IMessageBroker"/> contract.
    /// </para>
    /// <para>
    /// <b>Limitations:</b>
    /// The <see cref="Subscribe{T}"/> method is not implemented because MassTransit uses a declarative
    /// consumer registration model (Consumer&lt;T&gt;) rather than a functional callback style.
    /// </para>
    /// </remarks>
    public class MassTransitMessageBroker : IMessageBroker
    {
        private readonly IPublishEndpoint _publishEndpoint;

        /// <summary>
        /// Initializes a new instance of the <see cref="MassTransitMessageBroker"/>.
        /// </summary>
        public MassTransitMessageBroker(IPublishEndpoint publishEndpoint)
        {
            _publishEndpoint = publishEndpoint;
        }

        /// <summary>
        /// Publishes a message to the broker using MassTransit's topology.
        /// </summary>
        /// <typeparam name="T">The message type.</typeparam>
        /// <param name="message">The message payload.</param>
        /// <param name="exchange">Ignored by this implementation (handled by MassTransit topology).</param>
        /// <param name="routingKey">Ignored by this implementation.</param>
        /// <returns>A task representing the publish operation.</returns>
        public async Task PublishAsync<T>(T message, string exchange, string routingKey) where T : class
        {
            // Note: MassTransit automatically routes messages to exchanges based on the type T.
            // The 'exchange' and 'routingKey' parameters are legacy artifacts of the raw RabbitMQ implementation
            // and are ignored here in favor of MassTransit's conventions.
            await _publishEndpoint.Publish(message);
        }

        /// <summary>
        /// Not Supported. Subscriptions should be defined as <see cref="IConsumer{T}"/> classes.
        /// </summary>
        public void Subscribe<T>(string queue, Func<T, Task> handle) where T : class
        {
            throw new NotImplementedException("MassTransit requires consumers to be registered via DI, not dynamically subscribed.");
        }
    }
}
