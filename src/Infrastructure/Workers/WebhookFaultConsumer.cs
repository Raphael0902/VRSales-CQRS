using System.Threading.Tasks;

using MassTransit;

using Microsoft.Extensions.Logging;

using StorIA.Core.Application.Messages;

namespace StorIA.Infrastructure.Workers
{
    public class WebhookFaultConsumer : IConsumer<Fault<SendWebhookNotification>>
    {
        private readonly ILogger<WebhookFaultConsumer> _logger;

        public WebhookFaultConsumer(ILogger<WebhookFaultConsumer> logger)
        {
            _logger = logger;
        }

        public Task Consume(ConsumeContext<Fault<SendWebhookNotification>> context)
        {
            var originalMessage = context.Message.Message;
            var exceptions = context.Message.Exceptions;

            _logger.LogError("Webhook delivery failed permanently for event {EventType} to {TargetUrl}. SubscriptionId: {SubscriptionId}. Exceptions: {Exceptions}",
                originalMessage.Payload.GetType().Name,
                originalMessage.Subscription.TargetUrl,
                originalMessage.Subscription.Id,
                exceptions);

            // Aqui poderíamos adicionar lógica para notificar o tenant ou desativar a subscrição.
            // Por agora, o registo detalhado da falha é suficiente.

            return Task.CompletedTask;
        }
    }
}
