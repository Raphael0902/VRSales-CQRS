using System.Text.Json;
using System.Threading.Tasks;

using MediatR;

using Microsoft.AspNetCore.Mvc;

using StorIA.Core.Application.Features.Events.Commands;

namespace StorIA.API.Controllers
{
    /// <summary>
    /// Controller for ingesting external events into the platform.
    /// </summary>
    [ApiController]
    [Route("api/v1/events")]
    public class EventsController : ControllerBase
    {
        private readonly IMediator _mediator;

        /// <summary>
        /// Initializes a new instance of the <see cref="EventsController"/> class.
        /// </summary>
        /// <param name="mediator">The MediatR instance.</param>
        public EventsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Ingests a generic event payload for processing.
        /// </summary>
        /// <remarks>
        /// <para>
        /// This endpoint accepts arbitrary JSON payloads associated with an event type.
        /// The system handles these events asynchronously (fire-and-forget pattern).
        /// </para>
        /// <para>
        /// <b>Idempotency:</b> Clients should provide an <c>Idempotency-Key</c> header to prevent duplicate processing.
        /// </para>
        /// </remarks>
        /// <param name="eventType">The type of the event (e.g., "order.created").</param>
        /// <param name="payload">The raw JSON payload of the event.</param>
        /// <returns>Accepted (202) if valid.</returns>
        [HttpPost("{eventType}")]
        public async Task<IActionResult> IngestEvent(string eventType, [FromBody] JsonElement payload)
        {
            await _mediator.Send(new IngestEventCommand { EventType = eventType, Payload = payload });
            return Accepted();
        }
    }
}
