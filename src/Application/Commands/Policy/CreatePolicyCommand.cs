using System;

using MediatR;

using StorIA.Core.Application.Common.Attributes;

namespace StorIA.Core.Application.Commands.Policy;

/// <summary>
/// Represents a command to create a new authorization policy within the system.
/// </summary>
/// <remarks>
/// This command is part of the CQRS pattern and encapsulates the data required to create a new
/// policy. It is handled by a dedicated MediatR handler that will validate the request,
/// create a new <see cref="Core.Domain.Entities.Aggregates.Policy"/> aggregate, and persist it.
/// The command itself is decorated with an <see cref="AuthorizeAttribute"/>, ensuring that only
/// principals with the "policies:create" permission can execute it.
/// </remarks>
[Authorize("policies:create")]
public class CreatePolicyCommand : IRequest<Guid>
{
    /// <summary>
    /// Gets or sets the unique name of the policy.
    /// </summary>
    /// <value>
    /// A string representing the policy name. This should be a human-readable identifier.
    /// Pre-conditions: Must not be null or empty. Should be unique within a tenant.
    /// </value>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a detailed description of the policy's purpose.
    /// </summary>
    /// <value>A string explaining what the policy does and when it applies.</value>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the actual policy definition content.
    /// </summary>
    /// <value>
    /// The policy code, typically written in the Rego language for Open Policy Agent (OPA).
    /// Pre-conditions: Must be a valid, parsable policy script.
    /// </value>
    public string Content { get; set; } = string.Empty;
}
