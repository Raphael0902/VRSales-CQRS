using System;
using System.Threading.Tasks;

using MediatR;

using Microsoft.AspNetCore.Mvc;

using StorIA.Core.Application.Features.Webhooks.Commands;
using StorIA.Core.Application.Features.Webhooks.Queries;

namespace StorIA.API.Controllers
{
    /// <summary>
    /// Controller for managing outbound webhook subscriptions.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Allows tenants to subscribe to domain events and receive notifications via HTTP callbacks.
    /// </para>
    /// </remarks>
    [ApiController]
    [Route("api/v1/webhooks")]
    public class WebhooksController : ControllerBase
    {
        private readonly IMediator _mediator;

        /// <summary>
        /// Initializes a new instance of the <see cref="WebhooksController"/> class.
        /// </summary>
        /// <param name="mediator">The MediatR instance.</param>
        public WebhooksController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Lists all active webhook subscriptions for the current tenant.
        /// </summary>
        /// <returns>A collection of subscriptions.</returns>
        [HttpGet]
        public async Task<IActionResult> GetSubscriptions()
        {
            var subscriptions = await _mediator.Send(new GetWebhookSubscriptionsQuery());
            return Ok(subscriptions);
        }

        /// <summary>
        /// Creates a new webhook subscription.
        /// </summary>
        /// <param name="command">The subscription details (URL, event types, secret).</param>
        /// <returns>The created subscription.</returns>
        [HttpPost]
        public async Task<IActionResult> CreateSubscription([FromBody] CreateWebhookSubscriptionCommand command)
        {
            var subscription = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetSubscriptionById), new { id = subscription.Id }, subscription);
        }

        /// <summary>
        /// Retrieves a specific subscription by ID.
        /// </summary>
        /// <param name="id">The subscription ID.</param>
        /// <returns>The subscription details.</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSubscriptionById(Guid id)
        {
            var subscription = await _mediator.Send(new GetWebhookSubscriptionByIdQuery { Id = id });
            if (subscription == null)
            {
                return NotFound();
            }
            return Ok(subscription);
        }

        /// <summary>
        /// Deletes a webhook subscription.
        /// </summary>
        /// <param name="id">The subscription ID.</param>
        /// <returns>No Content.</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSubscription(Guid id)
        {
            await _mediator.Send(new DeleteWebhookSubscriptionCommand { Id = id });
            return NoContent();
        }
    }
}
