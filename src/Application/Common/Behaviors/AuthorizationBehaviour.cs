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
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

using MediatR;

using StorIA.Core.Application.Common.Attributes;
using StorIA.Core.Application.Common.Exceptions;
using StorIA.Core.Application.Common.Interfaces;
using StorIA.Core.Application.Common.Services;

namespace StorIA.Core.Application.Common.Behaviours;

/// <summary>
/// Enforces Attribute-Based Access Control (ABAC) for MediatR requests as a pipeline behavior.
/// It intercepts requests decorated with <see cref="AuthorizeAttribute"/>, constructs a detailed
/// policy input, and queries an externalized Policy Decision Point (PDP) to make an authorization decision.
/// </summary>
/// <typeparam name="TRequest">The type of the MediatR request being handled.</typeparam>
/// <typeparam name="TResponse">The type of the response from the handler.</typeparam>
/// <remarks>
/// This behavior is a cornerstone of the application's security model, enabling fine-grained,
/// dynamic, and centrally managed authorization.
///
/// **Workflow:**
/// 1.  It inspects the incoming <typeparamref name="TRequest"/> for an <see cref="AuthorizeAttribute"/>.
/// 2.  If the attribute is not present, the request proceeds without authorization checks.
/// 3.  If present, it resolves the current user's principal via <see cref="IStoriaPrincipalResolver"/>.
/// 4.  It constructs a comprehensive input object for the policy engine, containing the **Subject** (who),
///     **Action** (what), **Resource** (on what), and **Context** (under which conditions).
/// 5.  The <see cref="IPolicyDecisionPoint"/> is invoked with this input to evaluate the policy.
/// 6.  An <see cref="StorIA.Core.Domain.Events.AuthorizationDecisionEvent"/> is published for auditing purposes,
///     recording the outcome of the decision.
/// 7.  If the decision is 'Deny', a <see cref="ForbiddenAccessException"/> is thrown.
/// 8.  If 'Permit', the request processing continues to the next stage in the pipeline.
/// </remarks>
/// <threadsafety>
/// This class is thread-safe. Its dependencies are expected to be resolved from a scoped dependency
/// injection container, ensuring that context is not shared across concurrent requests.
/// </threadsafety>
public class AuthorizationBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
{
    private readonly IStoriaPrincipalResolver _principalResolver;
    private readonly IPolicyDecisionPoint _pdp;
    private readonly IPublisher _mediator;

    /// <summary>
    /// Initializes a new instance of the <see cref="AuthorizationBehaviour{TRequest, TResponse}"/> class.
    /// </summary>
    /// <param name="principalResolver">The service to resolve the current authenticated principal's context.</param>
    /// <param name="pdp">The Policy Decision Point (e.g., an OPA client) that evaluates authorization policies.</param>
    /// <param name="mediator">The MediatR publisher used to dispatch audit events.</param>
    public AuthorizationBehaviour(
        IStoriaPrincipalResolver principalResolver,
        IPolicyDecisionPoint pdp,
        IPublisher mediator)
    {
        _principalResolver = principalResolver;
        _pdp = pdp;
        _mediator = mediator;
    }

    /// <summary>
    /// Intercepts and handles a request, applying authorization logic before proceeding.
    /// </summary>
    /// <param name="request">The incoming request object.</param>
    /// <param name="next">The delegate representing the next action in the processing pipeline.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation, containing the response from the next handler.</returns>
    /// <exception cref="UnauthorizedAccessException">
    /// Thrown when the request requires authorization, but no authenticated user principal is found.
    /// </exception>
    /// <exception cref="ForbiddenAccessException">
    /// Thrown when the Policy Decision Point denies the request based on the current user, action, and resource.
    /// </exception>
    /// <performance>
    /// This behavior introduces latency due to the policy evaluation step. If the PDP is a remote
    /// service, this will involve a network call. Caching strategies for policy decisions may be
    /// necessary for performance-critical paths.
    /// </performance>
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        // Retrieve the authorization attribute from the request class.
        var authorizeAttribute = request.GetType().GetCustomAttribute<AuthorizeAttribute>();
        if (authorizeAttribute == null)
        {
            // This request does not require authorization. Proceed immediately.
            return await next();
        }

        // Authorization is required. Resolve the current user's security principal.
        var principal = _principalResolver.GetCurrentPrincipal();

        // A principal is required to make an authorization decision.
        if (principal == null || principal.UserId == Guid.Empty)
        {
            // This indicates a programming error or a security breach attempt.
            // An endpoint requiring authorization was reached by an unauthenticated user.
            throw new UnauthorizedAccessException();
        }

        // CONSTRUCT ABAC INPUT:
        // Assemble a detailed input object for the policy engine (e.g., Open Policy Agent).
        // This structure provides the complete context needed for a rich, attribute-based decision.
        var policyInput = new
        {
            // SUBJECT: Who is making the request?
            subject = new
            {
                id = principal.UserId.ToString(),
                tenantId = principal.TenantId?.ToString(),
                roles = principal.Roles,
                permissions = principal.Permissions,
                attributes = principal.Attributes
            },

            // ACTION: What operation is being attempted?
            action = new
            {
                requiredPolicy = authorizeAttribute.Policy,
                requiredRoles = authorizeAttribute.Roles.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(r => r.Trim()),
                requiredPermissions = authorizeAttribute.Permissions.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(p => p.Trim())
            },

            // RESOURCE: What is being acted upon?
            // Passing the entire request allows the policy to make decisions based on its
            // properties (e.g., `itemId`, `tenantId`, `amount`).
            resource = request,

            // CONTEXT: What are the environmental conditions?
            // This can be expanded with IP address, time of day, device information, etc.
            context = new
            {
                requestRegion = Environment.GetEnvironmentVariable("CURRENT_REGION") ?? "default-region"
            }
        };

        // EVALUATE POLICY:
        // Delegate the authorization decision to the externalized policy engine.
        var isAuthorized = await _pdp.EvaluateAsync(policyInput);

        // AUDIT DECISION:
        // Create and publish an audit event regardless of the outcome. This is critical for security monitoring.
        var auditEvent = new StorIA.Core.Domain.Events.AuthorizationDecisionEvent(
            principal,
            typeof(TRequest).Name,
            authorizeAttribute.Policy,
            isAuthorized);
        await _mediator.Publish(auditEvent, cancellationToken);

        // ENFORCE DECISION:
        // If the policy engine denied the request, terminate processing and inform the user.
        if (!isAuthorized)
        {
            throw new ForbiddenAccessException("The user does not have the required permissions to perform this action.");
        }

        // PERMIT:
        // The user is authorized. Proceed with the request handler.
        return await next();
    }
}
