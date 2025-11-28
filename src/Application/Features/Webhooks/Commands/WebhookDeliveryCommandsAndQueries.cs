using System;
using System.Collections.Generic;

using MediatR;

using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Application.Features.Webhooks.Queries
{
    /// <summary>
    /// Represents a query to retrieve the delivery history for a specific webhook subscription.
    /// </summary>
    public class GetWebhookDeliveryHistoryQuery : IRequest<IEnumerable<WebhookDeliveryLog>>
    {
        /// <summary>Gets or sets the ID of the webhook subscription.</summary>
        public Guid SubscriptionId { get; set; }
    }
}

namespace StorIA.Core.Application.Features.Webhooks.Commands
{
    /// <summary>
    /// Represents a command to manually redeliver a specific webhook message.
    /// </summary>
    public class RedeliverWebhookCommand : IRequest
    {
        /// <summary>Gets or sets the ID of the original delivery log entry to be redelivered.</summary>
        public Guid DeliveryId { get; set; }
    }
}
