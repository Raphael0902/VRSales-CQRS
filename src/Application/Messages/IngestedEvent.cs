using System.Text.Json;

namespace StorIA.Core.Application.Messages
{
    public record IngestedEvent(string EventType, JsonElement Payload);
}
