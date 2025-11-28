using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using MassTransit;

using MediatR;

using StorIA.Core.Application.Features.Webhooks.Commands;
using StorIA.Core.Application.Features.Webhooks.Queries;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Application.Messages;
using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Application.Features.Webhooks.Handlers
{
    /// <summary>
    /// Handles commands and queries related to webhook delivery and history.
    /// </summary>
    public class WebhookDeliveryHandler : IRequestHandler<GetWebhookDeliveryHistoryQuery, IEnumerable<WebhookDeliveryLog>>,
                                          IRequestHandler<RedeliverWebhookCommand>
    {
        private readonly IWebhookDeliveryLogRepository _logRepository;
        private readonly IWebhookSubscriptionRepository _subscriptionRepository;
        private readonly IPublishEndpoint _publishEndpoint;
        private readonly IUserResolverService _userResolver;

        public WebhookDeliveryHandler(IWebhookDeliveryLogRepository logRepository, IWebhookSubscriptionRepository subscriptionRepository, IPublishEndpoint publishEndpoint, IUserResolverService userResolver)
        {
            _logRepository = logRepository;
            _subscriptionRepository = subscriptionRepository;
            _publishEndpoint = publishEndpoint;
            _userResolver = userResolver;
        }

        public async Task<IEnumerable<WebhookDeliveryLog>> Handle(GetWebhookDeliveryHistoryQuery request, CancellationToken cancellationToken)
        {
            return await _logRepository.GetBySubscriptionIdAsync(request.SubscriptionId);
        }

        public async Task Handle(RedeliverWebhookCommand request, CancellationToken cancellationToken)
        {
            var log = await _logRepository.GetByIdAsync(request.DeliveryId);
            if (log != null)
            {
                var tenantId = _userResolver.GetTenantId();
                var subscription = await _subscriptionRepository.GetByIdAsync(log.WebhookSubscriptionId, tenantId);
                if (subscription != null)
                {
                    await _publishEndpoint.Publish(new SendWebhookNotification(subscription, log.RequestBody));
                }
            }
        }
    }
}
