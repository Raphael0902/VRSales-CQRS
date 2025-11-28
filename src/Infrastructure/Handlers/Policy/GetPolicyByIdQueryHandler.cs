using System;
using System.Threading;
using System.Threading.Tasks;

using MediatR;

using StorIA.Core.Application.Common.Exceptions;
using StorIA.Core.Application.Common.Interfaces;
using StorIA.Core.Application.Common.Services;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Application.Queries.Policy;
using StorIA.Core.Domain.Entities.Aggregates;

namespace StorIA.Infrastructure.Handlers.Policy;

/// <summary>
/// Retrieves a policy definition by its ID.
/// </summary>
public class GetPolicyByIdQueryHandler : IRequestHandler<GetPolicyByIdQuery, PolicyDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IStoriaPrincipalResolver _principalResolver;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetPolicyByIdQueryHandler"/>.
    /// </summary>
    public GetPolicyByIdQueryHandler(IUnitOfWork unitOfWork, IStoriaPrincipalResolver principalResolver)
    {
        _unitOfWork = unitOfWork;
        _principalResolver = principalResolver;
    }

    /// <summary>
    /// Executes the query.
    /// </summary>
    /// <param name="request">Query parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The policy DTO.</returns>
    /// <exception cref="ForbiddenAccessException">Thrown if the user tries to access a policy from another tenant.</exception>
    /// <exception cref="NotFoundException">Thrown if the policy does not exist.</exception>
    public async Task<PolicyDto> Handle(GetPolicyByIdQuery request, CancellationToken cancellationToken)
    {
        var principal = _principalResolver.GetCurrentPrincipal();
        if (!principal.TenantId.HasValue)
        {
            throw new InvalidOperationException("Tenant ID is missing from principal.");
        }
        var tenantId = principal.TenantId.Value;

        var policy = await _unitOfWork.Policies.GetByIdAsync(request.Id);

        if (policy == null)
        {
            throw new NotFoundException(nameof(Policy), request.Id);
        }

        // Multi-tenancy check
        if (policy.TenantId != tenantId)
        {
            throw new ForbiddenAccessException();
        }

        return new PolicyDto
        {
            Id = policy.Id,
            Name = policy.Name,
            Description = policy.Description,
            Content = policy.Content,
            Version = policy.Version,
            IsActive = policy.IsActive,
            CreatedAt = policy.CreatedAt,
            UpdatedAt = policy.UpdatedAt
        };
    }
}
