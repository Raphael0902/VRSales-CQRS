using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using MediatR;

using StorIA.Core.Application.Features.Webhooks.Commands;
using StorIA.Core.Application.Features.Webhooks.Queries;
using StorIA.Core.Application.Common.Exceptions;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Application.Features.Webhooks.Handlers
{
    /// <summary>
    /// Handles commands related to webhook subscriptions (Create, Delete).
    /// </summary>
    public class WebhookCommandHandler : IRequestHandler<CreateWebhookSubscriptionCommand, WebhookSubscription>,
                                         IRequestHandler<DeleteWebhookSubscriptionCommand>
    {
        private readonly IWebhookSubscriptionRepository _repository;
        private readonly IUserResolverService _userResolver;

        public WebhookCommandHandler(IWebhookSubscriptionRepository repository, IUserResolverService userResolver)
        {
            _repository = repository;
            _userResolver = userResolver;
        }

        public async Task<WebhookSubscription> Handle(CreateWebhookSubscriptionCommand request, CancellationToken cancellationToken)
        {
            var tenantId = _userResolver.GetTenantId();
            var subscription = new WebhookSubscription
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                EventType = request.EventType,
                TargetUrl = request.TargetUrl,
                Secret = Guid.NewGuid().ToString("N"),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            await _repository.CreateAsync(subscription);
            return subscription;
        }

        public async Task Handle(DeleteWebhookSubscriptionCommand request, CancellationToken cancellationToken)
        {
            var tenantId = _userResolver.GetTenantId();
            await _repository.DeleteAsync(request.Id, tenantId);
        }
    }

    /// <summary>
    /// Handles queries related to webhook subscriptions.
    /// </summary>
    public class WebhookQueryHandler : IRequestHandler<GetWebhookSubscriptionByIdQuery, WebhookSubscription>,
                                        IRequestHandler<GetWebhookSubscriptionsQuery, IEnumerable<WebhookSubscription>>
    {
        private readonly IWebhookSubscriptionRepository _repository;
        private readonly IUserResolverService _userResolver;

        public WebhookQueryHandler(IWebhookSubscriptionRepository repository, IUserResolverService userResolver)
        {
            _repository = repository;
            _userResolver = userResolver;
        }

        public async Task<WebhookSubscription> Handle(GetWebhookSubscriptionByIdQuery request, CancellationToken cancellationToken)
        {
            var tenantId = _userResolver.GetTenantId();
            var webhook = await _repository.GetByIdAsync(request.Id, tenantId);
            if (webhook == null)
            {
                throw new NotFoundException(nameof(WebhookSubscription), request.Id);
            }
            return webhook;
        }

        public async Task<IEnumerable<WebhookSubscription>> Handle(GetWebhookSubscriptionsQuery request, CancellationToken cancellationToken)
        {
            var tenantId = _userResolver.GetTenantId();
            return await _repository.ListByTenantAsync(tenantId);
        }
    }
}
