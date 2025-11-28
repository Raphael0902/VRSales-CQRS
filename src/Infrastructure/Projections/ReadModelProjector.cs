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
using System;
using System.Threading.Tasks;

using Microsoft.Extensions.DependencyInjection;

using StorIA.Core.Domain.Events;

namespace StorIA.Infrastructure.Projections
{
    /// <summary>
    /// The central engine for the Read Side of the CQRS architecture.
    /// Dispatches a single domain event to all registered Projections that are interested in it.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Mechanism:</b>
    /// Uses Reflection (specifically `MakeGenericType`) to dynamically resolve `IProjection&lt;TEvent&gt;`
    /// from the Dependency Injection container. This allows new projections to be added just by implementing
    /// the interface, without modifying this dispatcher (Open/Closed Principle).
    /// </para>
    /// </remarks>
    public class ReadModelProjector : IReadModelProjector
    {
        private readonly IServiceProvider _serviceProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReadModelProjector"/>.
        /// </summary>
        /// <param name="serviceProvider">Used to resolve projection instances dynamically.</param>
        public ReadModelProjector(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        /// <summary>
        /// Routes the domain event to all matching projections.
        /// </summary>
        /// <param name="domainEvent">The event to project.</param>
        public async Task Project(IDomainEvent domainEvent)
        {
            var eventType = domainEvent.GetType();
            // Construct the closed generic type IProjection<TConcreteEvent>
            var projectionType = typeof(IProjection<>).MakeGenericType(eventType);

            // Resolve all handlers (there might be multiple projections for one event)
            var projections = _serviceProvider.GetServices(projectionType);

            foreach (var projection in projections)
            {
                if (projection != null)
                {
                    var handleMethod = projection.GetType().GetMethod("Handle");
                    if (handleMethod != null)
                    {
                        // Invoke Handle(TEvent @event)
                        if (handleMethod.Invoke(projection, new object[] { domainEvent }) is Task task)
                        {
                            await task;
                        }
                    }
                }
            }
        }
    }
}
