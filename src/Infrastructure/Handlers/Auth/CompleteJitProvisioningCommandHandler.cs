using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

using MediatR;

using StorIA.Core.Application.Common.Exceptions;
using StorIA.Core.Application.Common.Services;
using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Features.Auth.Commands;
using StorIA.Core.Application.Interfaces;

namespace StorIA.Infrastructure.Handlers.Auth;

/// <summary>
/// Handles the completion step of the Just-In-Time (JIT) provisioning workflow.
/// This handler is invoked when a user has been authenticated by an external IdP (via the JIT middleware)
/// and needs to be formally created or updated in the local user directory.
/// </summary>
/// <remarks>
/// <para>
/// <b>Flow:</b>
/// <list type="number">
/// <item>Validates that the current request is running under a temporary "Provisioning" principal.</item>
/// <item>Extracts the IdP ID from the temporary claims.</item>
/// <item>Delegates to <see cref="IUserProvisioningService"/> to persist the user entity.</item>
/// <item>Generates a final, full-scope Access Token for the newly provisioned user.</item>
/// </list>
/// </para>
/// </remarks>
public class CompleteJitProvisioningCommandHandler : IRequestHandler<CompleteJitProvisioningCommand, AuthResultDto>
{
    private readonly IUserProvisioningService _userProvisioningService;
    private readonly IAuthService _authService;
    private readonly IStoriaPrincipalResolver _principalResolver;

    /// <summary>
    /// Initializes a new instance of the <see cref="CompleteJitProvisioningCommandHandler"/>.
    /// </summary>
    public CompleteJitProvisioningCommandHandler(
        IUserProvisioningService userProvisioningService,
        IAuthService authService,
        IStoriaPrincipalResolver principalResolver)
    {
        _userProvisioningService = userProvisioningService;
        _authService = authService;
        _principalResolver = principalResolver;
    }

    /// <summary>
    /// Executes the provisioning logic.
    /// </summary>
    /// <param name="request">The command payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>An authentication result containing the final access token.</returns>
    /// <exception cref="UnauthorizedAccessException">Thrown if the current principal is invalid.</exception>
    /// <exception cref="BadRequestException">Thrown if the temporary principal lacks the required IdP ID claim.</exception>
    public async Task<AuthResultDto> Handle(CompleteJitProvisioningCommand request, CancellationToken cancellationToken)
    {
        var principal = _principalResolver.GetClaimsPrincipal() ??
                        throw new UnauthorizedAccessException("Cannot complete JIT provisioning without a valid user principal.");

        var idpIdClaim = principal.FindFirst("storia:idp_id");
        if (!Guid.TryParse(idpIdClaim?.Value, out var providerId))
        {
            throw new BadRequestException("Invalid or missing identity provider ID claim. The provisioning flow may have been tampered with.");
        }

        // Provision the user in the local database (create or update).
        // This step converts external claims (e.g., from Okta/ADFS) into internal user attributes.
        var user = await _userProvisioningService.ProvisionUserAsync(providerId, principal.Claims);

        // Generate a new, final JWT for the user.
        // CRITICAL: This token will contain all application-specific claims (permissions, roles)
        // and will NOT contain the temporary JIT-specific claims, effectively "upgrading" the session.
        var tokenResult = await _authService.GenerateTokenForUserAsync(user);

        return tokenResult;
    }
}
