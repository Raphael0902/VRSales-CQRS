using System.Threading.Tasks;

using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using StorIA.Core.Application.Features.Auth.Commands;

namespace StorIA.API.Controllers
{
    /// <summary>
    /// Controller for handling federated authentication workflows.
    /// </summary>
    [ApiController]
    [Route("api/auth")]
    public class FederatedAuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        /// <summary>
        /// Initializes a new instance of the <see cref="FederatedAuthController"/> class.
        /// </summary>
        /// <param name="mediator">The MediatR instance.</param>
        public FederatedAuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Completes the Just-in-Time (JIT) provisioning process for an externally authenticated user.
        /// </summary>
        /// <remarks>
        /// <para>
        /// This endpoint is the second step in the JIT flow. It must be called with a temporary access token
        /// containing the <c>storia:action = provision_jit</c> claim, which is issued after a successful
        /// login with an external Identity Provider (IdP) (SAML/OIDC).
        /// </para>
        /// <para>
        /// The <see cref="CompleteJitProvisioningCommand"/> will create or update the local user record
        /// and return a final, fully-privileged JWT.
        /// </para>
        /// </remarks>
        /// <returns>A new JWT token with standard application claims.</returns>
        /// <response code="200">Returns the final authentication result.</response>
        /// <response code="401">If the temporary token is missing or invalid.</response>
        /// <response code="403">If the 'RequiresJitProvisioning' policy is not met.</response>
        [HttpPost("provision")]
        [Authorize(Policy = "RequiresJitProvisioning")]
        public async Task<IActionResult> Provision()
        {
            // ACTION:
            // Delegate the provisioning logic to the application layer command handler.
            var result = await _mediator.Send(new CompleteJitProvisioningCommand());

            return Ok(result);
        }
    }
}
