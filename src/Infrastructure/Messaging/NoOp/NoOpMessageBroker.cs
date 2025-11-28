using System;
using System.Threading.Tasks;

using StorIA.Core.Application.Interfaces;

namespace StorIA.Infrastructure.Messaging.NoOp
{
    /// <summary>
    /// A Null Object implementation of the <see cref="IMessageBroker"/>.
    /// Used when the messaging infrastructure is disabled or unavailable.
    /// </summary>
    public class NoOpMessageBroker : IMessageBroker
    {
        /// <summary>
        /// Absorbs the message publication without error.
        /// </summary>
        public Task PublishAsync<T>(T message, string exchange, string routingKey) where T : class
        {
            return Task.CompletedTask;
        }

        /// <summary>
        /// Performs no action for subscription registration.
        /// </summary>
        public void Subscribe<T>(string queue, Func<T, Task> handle) where T : class
        {
            // No-op
        }
    }
}
