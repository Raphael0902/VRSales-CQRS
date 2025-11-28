/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 * Original File Author: Pedro Henrique (phkaiser13)
 *
 * License:
 *   Licensed under the Apache License, Version 2.0 (the "License");
 *   you may an not use this file except in compliance with the License.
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
using System.Threading;
using System.Threading.Tasks;

using MediatR;

using StorIA.Core.Application.Common.Interfaces;
using StorIA.Core.Application.DTOs.Audit;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain;
using StorIA.Core.Domain.Events;

namespace StorIA.Core.Infrastructure.Consumers
{
    /// <summary>
    /// A MediatR consumer that intercepts all domain events to feed the enterprise Audit Trail.
    /// Acts as a "Wire Tap" integration pattern.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Process:</b>
    /// <list type="number">
    /// <item>Listens for any <see cref="IDomainEvent"/>.</item>
    /// <item>Filters for events marked with the <see cref="IAuditEvent"/> interface.</item>
    /// <item>Enriches the event with context (Who, When) from the <see cref="IPrincipalContext"/>.</item>
    /// <item>Publishes the audit record to a dedicated "Audit" topic on the Message Broker.</item>
    /// </list>
    /// </para>
    /// </remarks>
    public class DomainEventAuditConsumer : INotificationHandler<IDomainEvent>
    {
        private readonly IMessageBroker _messageBroker;
        private readonly IPrincipalContext _principalContext;

        /// <summary>
        /// Initializes a new instance of the <see cref="DomainEventAuditConsumer"/>.
        /// </summary>
        public DomainEventAuditConsumer(IMessageBroker messageBroker, IPrincipalContext principalContext)
        {
            _messageBroker = messageBroker;
            _principalContext = principalContext;
        }

        /// <summary>
        /// Handles the domain event.
        /// </summary>
        /// <param name="notification">The event.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        public async Task Handle(IDomainEvent notification, CancellationToken cancellationToken)
        {
            // Filtering: Only relevant events are audited to reduce noise.
            if (notification is not IAuditEvent)
            {
                return;
            }

            var auditEvent = new AuditEvent(notification, _principalContext.Principal);

            // Publish to the Audit Queue.
            // This decoupling ensures that audit logging latency or failures do not impact the core transaction.
            await _messageBroker.PublishAsync(auditEvent, "storia.audit.raw", $"audit.{notification.GetType().Name}");
        }
    }
}
