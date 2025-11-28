using System.Text.Json;

using MediatR;

namespace StorIA.Core.Application.Features.Events.Commands
{
    /// <summary>
    /// Represents a command to ingest an external event into the system.
    /// </summary>
    /// <remarks>
    /// This command is used for the universal event ingestion API endpoint. It allows external
    /// systems to push events into the application. The handler for this command is responsible
    /// for validating the event, mapping it to an internal domain event, and dispatching it
    /// for processing by other parts of the system, such as projections or workflows.
    /// </remarks>
    public class IngestEventCommand : IRequest
    {
        /// <summary>
        /// Gets or sets the type of the event being ingested (e.g., "user.created", "order.placed").
        /// </summary>
        public string EventType { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the payload of the event, represented as a raw JSON element.
        /// </summary>
        public JsonElement Payload { get; set; }
    }
}
