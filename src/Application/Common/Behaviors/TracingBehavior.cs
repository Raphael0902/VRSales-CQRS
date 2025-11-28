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
using System.Diagnostics;

using MediatR;

using StorIA.Core.Application.Interfaces;

namespace StorIA.Core.Application.Common.Behaviors
{
    /// <summary>
    /// A MediatR pipeline behavior responsible for enriching distributed tracing data.
    /// It adds business-relevant context, such as tenant and user identifiers, to the current
    /// <see cref="Activity"/> (span) for improved observability.
    /// </summary>
    /// <typeparam name="TRequest">The type of the MediatR request.</typeparam>
    /// <typeparam name="TResponse">The type of the MediatR response.</typeparam>
    /// <remarks>
    /// This behavior acts as a middleware in the request pipeline. It inspects the current
    /// tracing activity and enhances it with critical, application-specific information.
    /// This allows tracing systems (like Jaeger or Zipkin) to correlate traces not just by
    /// service calls, but also by business concepts like which tenant or user initiated the action.
    /// It also supports adding arbitrary business tags by having requests implement the
    /// <see cref="IRequestWithBusinessContext"/> interface.
    /// </remarks>
    /// <threadsafety>
    /// This behavior is thread-safe. It relies on the thread-local nature of <see cref="Activity.Current"/>
    /// and a scoped <see cref="IUserResolverService"/> to ensure context is correctly applied.
    /// </threadsafety>
    public class TracingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
    {
        private readonly IUserResolverService _userResolverService;

        /// <summary>
        /// Initializes a new instance of the <see cref="TracingBehavior{TRequest, TResponse}"/> class.
        /// </summary>
        /// <param name="userResolverService">
        /// The service used to resolve the current user and tenant context.
        /// This is expected to be a scoped service that can provide context for the current request.
        /// </param>
        public TracingBehavior(IUserResolverService userResolverService)
        {
            _userResolverService = userResolverService;
        }

        /// <summary>
        /// Handles the request by adding tracing tags to the current activity and then
        /// passing the request to the next handler in the pipeline.
        /// </summary>
        /// <param name="request">The incoming MediatR request.</param>
        /// <param name="next">The delegate for the next action in the pipeline.</param>
        /// <param name="cancellationToken">A token for cancellation.</param>
        /// <returns>A task representing the asynchronous operation, with the handler's response.</returns>
        /// <performance>
        /// The overhead of this behavior is minimal, involving a few dictionary lookups and string
        /// operations. It does not perform I/O and has a negligible impact on request latency.
        /// </performance>
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            var activity = Activity.Current;

            // Only add tags if there is an active listener for tracing data.
            if (activity != null)
            {
                // Enrich the trace with core, system-wide context.
                activity.AddTag("storia.tenant_id", _userResolverService.GetTenantId().ToString());
                activity.AddTag("storia.user_id", _userResolverService.GetUserId().ToString());

                // Allow individual requests to provide additional, business-specific context.
                if (request is IRequestWithBusinessContext requestWithContext)
                {
                    foreach (var tag in requestWithContext.GetBusinessTags())
                    {
                        activity.AddTag(tag.Key, tag.Value);
                    }
                }
            }

            // Proceed with the pipeline.
            return await next();
        }
    }

    /// <summary>
    /// Defines a contract for MediatR requests that can provide additional,
    /// business-specific context for distributed tracing.
    /// </summary>
    /// <remarks>
    /// Implement this interface on a Command or Query class when you need to add
    /// specific, high-cardinality data to a trace that is only available within
    /// that request's context. For example, an `UpdateOrderItemCommand` might
    /// add tags for `order.id` and `product.id`.
    /// </remarks>
    public interface IRequestWithBusinessContext
    {
        /// <summary>
        /// Gets a dictionary of business-specific tags to be added to the current tracing activity.
        /// </summary>
        /// <returns>
        /// A dictionary where the key is the tag name and the value is the tag value.
        /// Tag names should be concise and follow a consistent naming convention (e.g., 'noun.verb').
        /// </returns>
        Dictionary<string, object> GetBusinessTags();
    }
}
