using System;

using MediatR;

using StorIA.Core.Application.Common.Attributes;

namespace StorIA.Core.Application.Commands.Policy;

/// <summary>
/// Represents a command to publish an existing authorization policy to the Policy Decision Point (PDP).
/// </summary>
/// <remarks>
/// Publishing a policy makes it active and available for evaluation by the PDP (e.g., Open Policy Agent).
/// This command instructs the system to take the specified policy from its persistent storage
/// and push it to the live policy engine. The <see cref="AuthorizeAttribute"/> ensures that
/// only users with "policies:update" permission can perform this action, treating publishing
/// as a form of update.
/// </remarks>
[Authorize("policies:update")]
public class PublishPolicyCommand : IRequest<Unit>
{
    /// <summary>
    /// Gets or sets the unique identifier of the policy to be published.
    /// </summary>
    /// <value>The GUID of the target policy.</value>
    public Guid Id { get; set; }
}
