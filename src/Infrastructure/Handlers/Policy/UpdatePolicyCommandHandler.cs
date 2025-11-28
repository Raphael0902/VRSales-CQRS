using System;
using System.Threading;
using System.Threading.Tasks;

using MediatR;

using StorIA.Core.Application.Commands.Policy;
using StorIA.Core.Application.Common.Exceptions;
using StorIA.Core.Application.Common.Interfaces;
using StorIA.Core.Application.Common.Services;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities.Aggregates;

namespace StorIA.Infrastructure.Handlers.Policy;

/// <summary>
/// Updates the content of an existing policy draft.
/// </summary>
public class UpdatePolicyCommandHandler : IRequestHandler<UpdatePolicyCommand, int>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IStoriaPrincipalResolver _principalResolver;

    /// <summary>
    /// Initializes a new instance of the <see cref="UpdatePolicyCommandHandler"/>.
    /// </summary>
    public UpdatePolicyCommandHandler(IUnitOfWork unitOfWork, IStoriaPrincipalResolver principalResolver)
    {
        _unitOfWork = unitOfWork;
        _principalResolver = principalResolver;
    }

    /// <summary>
    /// Executes the update.
    /// </summary>
    /// <returns>The new version number of the policy.</returns>
    public async Task<int> Handle(UpdatePolicyCommand request, CancellationToken cancellationToken)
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

        if (policy.TenantId != tenantId)
        {
            throw new ForbiddenAccessException();
        }

        // Domain Logic: Update increments version if content changes.
        policy.Update(request.Description, request.Content);

        _unitOfWork.Policies.Update(policy);
        await _unitOfWork.CompleteAsync();

        return policy.Version;
    }
}
