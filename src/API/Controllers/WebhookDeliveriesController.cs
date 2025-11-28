using System;
using System.Threading.Tasks;

using MediatR;

using Microsoft.AspNetCore.Mvc;

using StorIA.Core.Application.Features.Webhooks.Commands;
using StorIA.Core.Application.Features.Webhooks.Queries;

namespace StorIA.API.Controllers
{
    /// <summary>
    /// Controller for inspecting and managing webhook delivery history.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Provides access to the delivery logs (success/failure) and allows for manual redelivery of failed webhooks.
    /// </para>
    /// </remarks>
    [ApiController]
    [Route("api/v1/webhook-deliveries")]
    public class WebhookDeliveriesController : ControllerBase
    {
        private readonly IMediator _mediator;

        /// <summary>
        /// Initializes a new instance of the <see cref="WebhookDeliveriesController"/> class.
        /// </summary>
        /// <param name="mediator">The MediatR instance.</param>
        public WebhookDeliveriesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Retrieves the delivery history for a specific subscription.
        /// </summary>
        /// <param name="subscriptionId">The subscription ID.</param>
        /// <returns>A list of delivery attempts.</returns>
        [HttpGet("{subscriptionId}")]
        public async Task<IActionResult> GetDeliveryHistory(Guid subscriptionId)
        {
            var history = await _mediator.Send(new GetWebhookDeliveryHistoryQuery { SubscriptionId = subscriptionId });
            return Ok(history);
        }

        /// <summary>
        /// Manually triggers a redelivery of a previously attempted webhook.
        /// </summary>
        /// <remarks>
        /// <para>
        /// This is useful for retrying webhooks that failed due to temporary receiver downtime after the automatic retries have been exhausted.
        /// </para>
        /// </remarks>
        /// <param name="deliveryId">The ID of the past delivery attempt to retry.</param>
        /// <returns>Accepted if the redelivery was queued.</returns>
        [HttpPost("{deliveryId}/redeliver")]
        public async Task<IActionResult> RedeliverWebhook(Guid deliveryId)
        {
            await _mediator.Send(new RedeliverWebhookCommand { DeliveryId = deliveryId });
            return Accepted();
        }
    }
}
