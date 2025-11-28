using System;

namespace StorIA.Core.Domain.Entities
{
    /// <summary>
    /// Log record of a webhook delivery attempt.
    /// </summary>
    /// <remarks>
    /// Used for auditing and debugging integration issues.
    /// </remarks>
    public class WebhookDeliveryLog
    {
        /// <summary>
        /// Unique identifier of the log entry.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Foreign key referencing the subscription.
        /// </summary>
        public Guid WebhookSubscriptionId { get; set; }

        /// <summary>
        /// Time of the delivery attempt.
        /// </summary>
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// Indicates if the delivery was successful (usually HTTP 2xx).
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// HTTP status code returned by the external server.
        /// </summary>
        public int StatusCode { get; set; }

        /// <summary>
        /// The payload sent in the request body.
        /// </summary>
        public string RequestBody { get; set; } = string.Empty;

        /// <summary>
        /// The content returned by the external server.
        /// </summary>
        public string ResponseBody { get; set; } = string.Empty;
    }
}
