using System;
using System.Threading;
using System.Threading.Tasks;

using MediatR;

using StorIA.Core.Application.Commands.Policy;
using StorIA.Core.Application.Common.Interfaces;
using StorIA.Core.Application.Common.Services;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities.Aggregates;

namespace StorIA.Infrastructure.Handlers.Policy;

/// <summary>
/// Handles the creation of a new ABAC policy document.
/// </summary>
public class CreatePolicyCommandHandler : IRequestHandler<CreatePolicyCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IStoriaPrincipalResolver _principalResolver;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreatePolicyCommandHandler"/>.
    /// </summary>
    public CreatePolicyCommandHandler(IUnitOfWork unitOfWork, IStoriaPrincipalResolver principalResolver)
    {
        _unitOfWork = unitOfWork;
        _principalResolver = principalResolver;
    }

    /// <summary>
    /// Creates a new policy for the current tenant.
    /// </summary>
    /// <param name="request">Policy content and metadata.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The ID of the new policy.</returns>
    public async Task<Guid> Handle(CreatePolicyCommand request, CancellationToken cancellationToken)
    {
        var principal = _principalResolver.GetCurrentPrincipal();
        if (!principal.TenantId.HasValue)
        {
            throw new InvalidOperationException("Tenant ID is missing from principal.");
        }
        var tenantId = principal.TenantId.Value;

        var policy = Core.Domain.Entities.Aggregates.Policy.Create(
            tenantId,
            request.Name,
            request.Description,
            request.Content
        );

        await _unitOfWork.Policies.AddAsync(policy);
        await _unitOfWork.CompleteAsync();

        return policy.Id;
    }
}
