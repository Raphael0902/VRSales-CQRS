/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 * Original File Author: Pedro Henrique (phkaiser13)
 *
 * License:
 *   Licensed under the Apache License, Version 2.0 (the "License");
 *   you may not use this file except in compliance with the License.
 *   You may obtain a copy of the License at:
 *       http://www.apache.org/licenses/LICENSE-2.0
 *   This software is distributed on an "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS
 *   OF ANY KIND, either express or implied. See the License for the specific language 
 *   governing permissions and limitations under the License.
 *
 * Distribution & Contribution:
 *   This project is open-source and contributions are welcome. Please visit 
 *   https://github.com/phkaiser13/Storia-LITE for documentation, issue tracking, and contribution guidelines.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using System.Threading.Tasks;

using StorIA.Core.Application.Common.Services;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Application.Interfaces.Events;
using StorIA.Core.Domain.Events;

namespace StorIA.Infrastructure.Events
{
    /// <summary>
    /// The central hub for propagating Domain Events to the rest of the system.
    /// Orchestrates the "Side Effects" of a domain change, including:
    /// <list type="bullet">
    /// <item>Integration Events (via Event Bus)</item>
    /// <item>Read Model updates (via Projection Manager)</item>
    /// <item>External Notifications (via Webhooks)</item>
    /// </list>
    /// </summary>
    public class DomainEventDispatcher : IDomainEventDispatcher
    {
        private readonly IEventBus _eventBus;
        private readonly IWebhookSubscriptionRepository _webhookRepository;
        private readonly IWebhookSender _webhookSender;
        private readonly IUserResolverService _userResolver;
        private readonly ProjectionManager _projectionManager;

        /// <summary>
        /// Initializes a new instance of the <see cref="DomainEventDispatcher"/>.
        /// </summary>
        public DomainEventDispatcher(
            IEventBus eventBus,
            IWebhookSubscriptionRepository webhookRepository,
            IWebhookSender webhookSender,
            IUserResolverService userResolver,
            ProjectionManager projectionManager)
        {
            _eventBus = eventBus;
            _webhookRepository = webhookRepository;
            _webhookSender = webhookSender;
            _userResolver = userResolver;
            _projectionManager = projectionManager;
        }

        /// <summary>
        /// Fan-out the domain event to all interested subsystems.
        /// </summary>
        /// <param name="domainEvent">The source event.</param>
        public async Task Dispatch(IDomainEvent domainEvent)
        {
            // 1. Publish to internal event bus (triggers MediatR handlers, Sagas, Workflows)
            await _eventBus.PublishAsync<IDomainEvent>(domainEvent);

            // 2. Synchronously update Projections (Consistency Requirement)
            await _projectionManager.DispatchEvent(domainEvent);

            // 3. Fire-and-forget Webhooks (External Integration)
            // We do not await this to prevent external latency from slowing down the API response.
            _ = SendWebhooksAsync(domainEvent);
        }

        private async Task SendWebhooksAsync(IDomainEvent domainEvent)
        {
            try
            {
                var tenantId = _userResolver.GetTenantId();
                var eventType = domainEvent.GetType().Name;
                var subscriptions = await _webhookRepository.GetByEventTypeAsync(eventType, tenantId);

                foreach (var subscription in subscriptions)
                {
                    var notification = new StorIA.Core.Application.Messages.SendWebhookNotification(subscription, domainEvent);
                    // Use the event bus to reliably deliver the webhook task to a background worker
                    // instead of sending it directly here.
                    await _eventBus.PublishAsync(notification);
                }
            }
            catch
            {
                // Swallow exceptions in fire-and-forget background task to avoid crashing the process.
                // In a real scenario, this should be logged to a background error channel.
            }
        }
    }
}
