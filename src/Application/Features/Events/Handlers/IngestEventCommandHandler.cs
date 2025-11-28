using System.Threading;
using System.Threading.Tasks;

using MediatR;

using StorIA.Core.Application.Features.Events.Commands;
using StorIA.Core.Application.Interfaces.Events;
using StorIA.Core.Application.Messages;

namespace StorIA.Core.Application.Features.Events.Handlers
{
    /// <summary>
    /// Handles the <see cref="IngestEventCommand"/> by publishing it to the application's event bus.
    /// </summary>
    /// <remarks>
    /// This handler acts as the entry point for externally ingested events into the application's
    /// internal messaging system. It takes the raw command, wraps it in a strongly-typed
    /// <see cref="IngestedEvent"/> message, and publishes it on the <see cref="IEventBus"/>.
    /// Downstream consumers can then subscribe to these events to trigger various business processes.
    /// </remarks>
    public class IngestEventCommandHandler : IRequestHandler<IngestEventCommand>
    {
        private readonly IEventBus _eventBus;

        /// <summary>
        /// Initializes a new instance of the <see cref="IngestEventCommandHandler"/> class.
        /// </summary>
        /// <param name="eventBus">The application's central event bus for publishing messages.</param>
        public IngestEventCommandHandler(IEventBus eventBus)
        {
            _eventBus = eventBus;
        }

        /// <summary>
        /// Handles the ingest event command.
        /// </summary>
        /// <param name="request">The <see cref="IngestEventCommand"/> to handle.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task that represents the asynchronous handling operation.</returns>
        public async Task Handle(IngestEventCommand request, CancellationToken cancellationToken)
        {
            var ingestedEvent = new IngestedEvent(request.EventType, request.Payload);
            await _eventBus.PublishAsync(ingestedEvent);
        }
    }
}
