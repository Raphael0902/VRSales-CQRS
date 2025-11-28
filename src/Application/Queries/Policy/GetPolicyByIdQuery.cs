using System;

using MediatR;

using StorIA.Core.Application.Common.Attributes;

namespace StorIA.Core.Application.Queries.Policy;

/// <summary>
/// Query to retrieve a specific policy by its ID.
/// Requires a role with read access to policies.
/// </summary>
[Authorize("policies:read")]
public class GetPolicyByIdQuery : IRequest<PolicyDto>
{
    public Guid Id { get; set; }
}

/// <summary>
/// Data Transfer Object for a Policy.
/// </summary>
public class PolicyDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public int Version { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
