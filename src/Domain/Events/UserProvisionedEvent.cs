using System;

using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Domain.Events;

/// <summary>
/// Event raised when a user is successfully provisioned via Just-in-Time (JIT) provisioning.
/// </summary>
/// <remarks>
/// This event triggers the assignment of default roles and permissions.
/// It implements <see cref="IAuditEvent"/> to ensure the provisioning action is logged for security auditing.
/// </remarks>
public record UserProvisionedEvent : DomainEventBase, IAuditEvent
{
    /// <summary>
    /// Gets the external identifier from the Identity Provider (e.g., 'sub' claim).
    /// </summary>
    public string? ExternalId { get; }

    /// <summary>
    /// Gets the authentication type used (e.g., "AuthenticationTypes.Federation").
    /// </summary>
    public string? AuthenticationType { get; }

    /// <summary>
    /// Gets the unique identifier of the Identity Provider that authenticated the user.
    /// </summary>
    public Guid IdentityProviderId { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="UserProvisionedEvent"/> class.
    /// </summary>
    /// <param name="user">The user entity that was provisioned.</param>
    /// <param name="identityProviderId">The ID of the IdP used.</param>
    public UserProvisionedEvent(User user, Guid identityProviderId) : base(user.Id)
    {
        ExternalId = user.ExternalId;
        AuthenticationType = user.AuthenticationType;
        IdentityProviderId = identityProviderId;
    }
}
