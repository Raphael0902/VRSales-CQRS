using MediatR;

using StorIA.Core.Application.DTOs;

namespace StorIA.Core.Application.Features.Auth.Commands;

/// <summary>
/// Represents the command to finalize the Just-In-Time (JIT) user provisioning process.
/// </summary>
/// <remarks>
/// This command is triggered after a user successfully authenticates via an external
/// Identity Provider (IdP) for the first time. It acts as a marker command, signaling
/// the system to complete the user provisioning flow.
///
/// The handler for this command does not take explicit parameters. Instead, it relies on
/// the <see cref="System.Security.Claims.ClaimsPrincipal"/> available in the current request
/// context. This principal, established during the external login callback, contains all the
/// necessary claims from the IdP. The handler uses these claims to create or update the
/// local user record and then generates a local authentication session (<see cref="AuthResultDto"/>),
/// completing the login process.
/// </remarks>
public class CompleteJitProvisioningCommand : IRequest<AuthResultDto>
{
    // This command is intentionally empty. It serves as a trigger for the handler,
    // which derives all necessary information from the ClaimsPrincipal associated with the
    // current authenticated context. This follows a pattern where the context, rather than
    // explicit data, drives the command's execution.
}
