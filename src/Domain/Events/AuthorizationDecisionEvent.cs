using System;
using System.Collections.Generic;

using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Domain.Events;

/// <summary>
/// Event raised when an ABAC authorization decision is made by the Policy Decision Point.
/// </summary>
/// <remarks>
/// This event is critical for security auditing. It captures who accessed what, when, and the outcome.
/// </remarks>
public record AuthorizationDecisionEvent : DomainEventBase, IAuditEvent
{
    /// <summary>
    /// Gets the tenant identifier associated with the request.
    /// </summary>
    public Guid? TenantId { get; }

    /// <summary>
    /// Gets the resource identifier being accessed.
    /// </summary>
    public string Resource { get; }

    /// <summary>
    /// Gets the action performed on the resource.
    /// </summary>
    public string Action { get; }

    /// <summary>
    /// Gets a value indicating whether the access was allowed or denied.
    /// </summary>
    public bool IsAuthorized { get; }

    /// <summary>
    /// Gets the dictionary of user attributes used during the policy evaluation.
    /// </summary>
    public IReadOnlyDictionary<string, string> Attributes { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="AuthorizationDecisionEvent"/> class.
    /// </summary>
    /// <param name="principal">The security principal requesting access.</param>
    /// <param name="resource">The target resource.</param>
    /// <param name="action">The action attempted.</param>
    /// <param name="isAuthorized">The decision result.</param>
    public AuthorizationDecisionEvent(StoriaPrincipal principal, string resource, string action, bool isAuthorized)
        : base(principal.UserId)
    {
        TenantId = principal.TenantId;
        Resource = resource;
        Action = action;
        IsAuthorized = isAuthorized;
        Attributes = principal.Attributes;
    }
}
