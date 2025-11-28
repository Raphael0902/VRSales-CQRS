using System;
using System.Collections.Generic;

using MediatR;

using StorIA.Core.Application.Common.Attributes;

namespace StorIA.Core.Application.Queries.Policy;

/// <summary>
/// Query to retrieve a list of all policies for the current tenant.
/// Requires a role with read access to policies.
/// </summary>
[Authorize("policies:read")]
public class ListPoliciesQuery : IRequest<IEnumerable<PolicyDto>>
{
    // TenantId will be resolved from the user's principal in the handler.
}
