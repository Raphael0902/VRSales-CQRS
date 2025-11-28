using System;

namespace StorIA.Core.Domain.Entities
{
    /// <summary>
    /// Represents a subscription to receive outbound webhooks for specific events.
    /// </summary>
    public class WebhookSubscription
    {
        /// <summary>
        /// Unique identifier of the subscription.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Identifier of the tenant that owns the subscription.
        /// </summary>
        public Guid TenantId { get; set; }

        /// <summary>
        /// The domain event type to listen for (e.g., "order.created").
        /// </summary>
        public string EventType { get; set; } = string.Empty;

        /// <summary>
        /// The external URL to which the payload will be POSTed.
        /// </summary>
        public string TargetUrl { get; set; } = string.Empty;

        /// <summary>
        /// Shared secret used to sign the webhook payload (HMAC).
        /// </summary>
        public string Secret { get; set; } = string.Empty;

        /// <summary>
        /// Indicates if the subscription is currently enabled.
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Timestamp of creation.
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }
}
