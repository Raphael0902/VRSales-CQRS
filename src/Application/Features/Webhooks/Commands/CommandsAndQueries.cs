using System;
using System.Collections.Generic;

using MediatR;

using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Application.Features.Webhooks.Commands
{
    /// <summary>
    /// Represents a command to create a new webhook subscription.
    /// </summary>
    public class CreateWebhookSubscriptionCommand : IRequest<WebhookSubscription>
    {
        /// <summary>Gets or sets the type of event to subscribe to (e.g., "item.created").</summary>
        public string EventType { get; set; } = string.Empty;

        /// <summary>Gets or sets the target URL where the webhook payload will be sent.</summary>
        public string TargetUrl { get; set; } = string.Empty;
    }

    /// <summary>
    /// Represents a command to delete a webhook subscription.
    /// </summary>
    public class DeleteWebhookSubscriptionCommand : IRequest
    {
        /// <summary>Gets or sets the ID of the subscription to delete.</summary>
        public Guid Id { get; set; }
    }
}

namespace StorIA.Core.Application.Features.Webhooks.Queries
{
    /// <summary>
    /// Represents a query to retrieve a webhook subscription by its ID.
    /// </summary>
    public class GetWebhookSubscriptionByIdQuery : IRequest<WebhookSubscription>
    {
        /// <summary>Gets or sets the ID of the subscription to retrieve.</summary>
        public Guid Id { get; set; }
    }

    /// <summary>
    /// Represents a query to retrieve all webhook subscriptions.
    /// </summary>
    public class GetWebhookSubscriptionsQuery : IRequest<IEnumerable<WebhookSubscription>>
    {
    }
}
