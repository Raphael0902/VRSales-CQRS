using System;

using MediatR;

using StorIA.Core.Application.Common.Attributes;

namespace StorIA.Core.Application.Commands.Policy;

/// <summary>
/// Represents a command to delete an existing authorization policy.
/// </summary>
/// <remarks>
/// This command encapsulates the request to remove a policy from the system.
/// The handler for this command will locate the specified policy, perform any
/// necessary validation (e.g., checking for dependencies), and then permanently
/// delete it. Authorization is enforced by the <see cref="AuthorizeAttribute"/>,
/// ensuring only users with the "policies:delete" permission can execute this action.
/// </remarks>
[Authorize("policies:delete")]
public class DeletePolicyCommand : IRequest<Unit>
{
    /// <summary>
    /// Gets or sets the unique identifier of the policy to be deleted.
    /// </summary>
    /// <value>The GUID of the target policy.</value>
    public Guid Id { get; set; }
}
