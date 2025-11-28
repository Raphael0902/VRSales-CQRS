using System;
using System.Threading.Tasks;

using MassTransit;

using StorIA.Core.Application.Interfaces;
using StorIA.Core.Application.Messages;

namespace StorIA.Infrastructure.Workers
{
    /// <summary>
    /// MassTransit Consumer that processes webhook delivery requests.
    /// Runs in a background worker process to offload HTTP latency from the main API.
    /// </summary>
    public class WebhookNotificationWorker : IConsumer<SendWebhookNotification>
    {
        private readonly IWebhookSender _webhookSender;
        private readonly IWebhookDeliveryLogRepository _logRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="WebhookNotificationWorker"/>.
        /// </summary>
        public WebhookNotificationWorker(IWebhookSender webhookSender, IWebhookDeliveryLogRepository logRepository)
        {
            _webhookSender = webhookSender;
            _logRepository = logRepository;
        }

        /// <summary>
        /// Consumes the notification message and attempts delivery.
        /// </summary>
        public async Task Consume(ConsumeContext<SendWebhookNotification> context)
        {
            var notification = context.Message;

            // Attempt delivery
            var (success, statusCode, responseBody) = await _webhookSender.SendWebhookAsync(notification.Subscription, notification.Payload);

            // Log result (whether success or failure)
            var log = new StorIA.Core.Domain.Entities.WebhookDeliveryLog
            {
                Id = Guid.NewGuid(),
                WebhookSubscriptionId = notification.Subscription.Id,
                Timestamp = DateTime.UtcNow,
                Success = success,
                StatusCode = statusCode,
                RequestBody = System.Text.Json.JsonSerializer.Serialize(notification.Payload),
                ResponseBody = responseBody
            };

            await _logRepository.AddAsync(log);

            // Note: If SendWebhookAsync throws (e.g., network error), MassTransit's retry policy (Polly)
            // configured in Program.cs will handle retries.
        }
    }
}
