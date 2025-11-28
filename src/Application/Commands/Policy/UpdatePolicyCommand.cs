using System;

using MediatR;

using StorIA.Core.Application.Common.Attributes;

namespace StorIA.Core.Application.Commands.Policy;

/// <summary>
/// Represents a command to update the content and/or description of an existing authorization policy.
/// </summary>
/// <remarks>
/// This command is used to modify a policy. The handler for this command will find the
/// specified policy by its ID and update its properties with the new values provided.
/// This action is protected by the <see cref="AuthorizeAttribute"/>, requiring the
/// principal to have "policies:update" permission.
/// </remarks>
[Authorize("policies:update")]
public class UpdatePolicyCommand : IRequest<int>
{
    /// <summary>
    /// Gets or sets the unique identifier of the policy to be updated.
    /// </summary>
    /// <value>The GUID of the target policy.</value>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the new description for the policy.
    /// </summary>
    /// <value>A string containing the updated description.</value>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the new content for the policy definition.
    /// </summary>
    /// <value>
    /// A string containing the new policy code (e.g., in Rego).
    /// Pre-condition: Must be a valid, parsable policy script.
    /// </value>
    public string Content { get; set; } = string.Empty;
}
