using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Application.Messages
{
    public record SendWebhookNotification(WebhookSubscription Subscription, object Payload);
}
