using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using MediatR;

using Microsoft.EntityFrameworkCore;

using StorIA.Core.Application.Commands.Policy;
using StorIA.Core.Application.Common.Exceptions;
using StorIA.Core.Application.Common.Interfaces;
using StorIA.Core.Application.Common.Services;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities.Aggregates;

namespace StorIA.Infrastructure.Handlers.Policy;

/// <summary>
/// Publishes a policy version, making it the active policy for the tenant.
/// </summary>
public class PublishPolicyCommandHandler : IRequestHandler<PublishPolicyCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IStoriaPrincipalResolver _principalResolver;
    private readonly IOpaPolicyPublisher _policyPublisher;

    /// <summary>
    /// Initializes a new instance of the <see cref="PublishPolicyCommandHandler"/>.
    /// </summary>
    public PublishPolicyCommandHandler(
        IUnitOfWork unitOfWork,
        IStoriaPrincipalResolver principalResolver,
        IOpaPolicyPublisher policyPublisher)
    {
        _unitOfWork = unitOfWork;
        _principalResolver = principalResolver;
        _policyPublisher = policyPublisher;
    }

    /// <summary>
    /// Activates the policy and pushes it to the OPA engine.
    /// </summary>
    public async Task<Unit> Handle(PublishPolicyCommand request, CancellationToken cancellationToken)
    {
        var principal = _principalResolver.GetCurrentPrincipal();
        if (!principal.TenantId.HasValue)
        {
            throw new InvalidOperationException("Tenant ID is missing from principal.");
        }
        var tenantId = principal.TenantId.Value;

        var policyToPublish = await _unitOfWork.Policies.GetByIdAsync(request.Id);

        if (policyToPublish == null)
        {
            throw new NotFoundException(nameof(Policy), request.Id);
        }

        if (policyToPublish.TenantId != tenantId)
        {
            throw new ForbiddenAccessException();
        }

        // Business Logic: Only one policy with a given name can be active at a time.
        var activePolicies = await _unitOfWork.Policies.ListByTenantAsync(tenantId);
        foreach (var activePolicy in activePolicies.Where(p => p.Name == policyToPublish.Name && p.Id != policyToPublish.Id && p.IsActive))
        {
            activePolicy.Deactivate();
            _unitOfWork.Policies.Update(activePolicy);
        }

        policyToPublish.Publish();
        _unitOfWork.Policies.Update(policyToPublish);

        await _unitOfWork.CompleteAsync();

        // Sync with OPA
        await _policyPublisher.PublishAsync(policyToPublish, cancellationToken);

        return Unit.Value;
    }
}
