using System.Threading.Tasks;

using StorIA.Core.Application.Interfaces.Events;
using StorIA.Core.Domain.Events;

namespace StorIA.Infrastructure.Messaging.NoOp
{
    /// <summary>
    /// A Null Object implementation of the <see cref="IDomainEventDispatcher"/>.
    /// Used when event dispatching (side-effects) is intentionally disabled, such as in certain testing scenarios
    /// or isolated data import jobs.
    /// </summary>
    public class NoOpDomainEventDispatcher : IDomainEventDispatcher
    {
        /// <summary>
        /// Absorbs the event without performing any action.
        /// </summary>
        public Task Dispatch(IDomainEvent domainEvent)
        {
            // No-op: The event is acknowledged but ignored.
            return Task.CompletedTask;
        }
    }
}
