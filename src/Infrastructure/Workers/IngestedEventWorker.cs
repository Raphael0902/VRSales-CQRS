using System.Text.Json;
using System.Threading.Tasks;

using MassTransit;

using Microsoft.Extensions.Logging;

using StorIA.Core.Application.Messages;

namespace StorIA.Infrastructure.Workers
{
    public class IngestedEventWorker : IConsumer<IngestedEvent>
    {
        private readonly ILogger<IngestedEventWorker> _logger;

        public IngestedEventWorker(ILogger<IngestedEventWorker> logger)
        {
            _logger = logger;
        }

        public Task Consume(ConsumeContext<IngestedEvent> context)
        {
            var ingestedEvent = context.Message;
            _logger.LogInformation(
                "Received ingested event of type '{EventType}': {Payload}",
                ingestedEvent.EventType,
                JsonSerializer.Serialize(ingestedEvent.Payload)
            );

            // In a real scenario, this is where you would trigger a workflow,
            // dispatch a command, or perform other business logic based on the event.
            return Task.CompletedTask;
        }
    }
}
