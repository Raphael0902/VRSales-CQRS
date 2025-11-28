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
/// Soft-deletes or removes a policy definition.
/// </summary>
public class DeletePolicyCommandHandler : IRequestHandler<DeletePolicyCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IStoriaPrincipalResolver _principalResolver;

    /// <summary>
    /// Initializes a new instance of the <see cref="DeletePolicyCommandHandler"/>.
    /// </summary>
    public DeletePolicyCommandHandler(IUnitOfWork unitOfWork, IStoriaPrincipalResolver principalResolver)
    {
        _unitOfWork = unitOfWork;
        _principalResolver = principalResolver;
    }

    /// <summary>
    /// Executes the deletion.
    /// </summary>
    /// <exception cref="ForbiddenAccessException">Thrown if attempting to delete another tenant's policy.</exception>
    public async Task<Unit> Handle(DeletePolicyCommand request, CancellationToken cancellationToken)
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

        // Physical removal from repository.
        // In a compliant system, this might be a soft delete or archived.
        _unitOfWork.Policies.Remove(policy);
        await _unitOfWork.CompleteAsync();

        return Unit.Value;
    }
}
