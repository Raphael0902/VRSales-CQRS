using System;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Mvc;

using StorIA.Core.Domain.Interfaces;

namespace StorIA.Api.Controllers;

/// <summary>
/// Controller for initiating SAML 2.0 authentication flows.
/// </summary>
/// <remarks>
/// <para>
/// This controller acts as the entry point for Service Provider-initiated SSO.
/// It validates the requested Identity Provider (IdP) and delegates the actual protocol handling
/// to the Sustainsys.Saml2 middleware via the <c>Challenge</c> result.
/// </para>
/// </remarks>
[ApiController]
[Route("api/saml")]
public class SamlController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>
    /// Initializes a new instance of the <see cref="SamlController"/> class.
    /// </summary>
    /// <param name="unitOfWork">The unit of work to access IdP configuration.</param>
    public SamlController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Initiates a SAML login flow for a specific Identity Provider.
    /// </summary>
    /// <param name="idp">The GUID identifier of the Identity Provider configuration.</param>
    /// <param name="redirectUrl">The URL to redirect the user to after successful login (default: "/").</param>
    /// <returns>A Challenge result that triggers the SAML middleware redirect.</returns>
    /// <response code="400">If the IdP identifier format is invalid.</response>
    /// <response code="404">If the IdP is not found, disabled, or not configured for SAML.</response>
    [HttpGet("login")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Login(string idp, [FromQuery] string redirectUrl = "/")
    {
        if (!Guid.TryParse(idp, out var providerId))
        {
            return BadRequest("Invalid identity provider identifier.");
        }

        // VALIDATION: Ensure the IdP is valid and active.
        var identityProvider = await _unitOfWork.IdentityProviders.GetByIdAsync(providerId);

        if (identityProvider == null || !identityProvider.IsEnabled || identityProvider.Protocol != Core.Domain.Enums.FederationProtocol.SAML)
        {
            return NotFound("The specified identity provider is not found or is not configured for SAML.");
        }

        // PROPERTIES:
        // Pass the return URL via AuthenticationProperties so the middleware can redirect back after ACS.
        var properties = new Microsoft.AspNetCore.Authentication.AuthenticationProperties
        {
            Items = { { "RelayState", redirectUrl } }
        };

        // CHALLENGE:
        // Trigger the authentication handler for the specific dynamic scheme ("saml-{guid}").
        return Challenge(properties, $"saml-{idp}");
    }

    /// <summary>
    /// Assertion Consumer Service (ACS) endpoint placeholder.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This endpoint is theoretically the target for the IdP's POST request containing the SAML Response.
    /// However, in this architecture, the <b>Sustainsys.Saml2 middleware intercepts the request</b>
    /// before it reaches this controller action.
    /// </para>
    /// <para>
    /// This method exists primarily for routing definition and API documentation purposes.
    /// </para>
    /// </remarks>
    [HttpPost("acs")]
    public IActionResult Acs()
    {
        // MIDDLEWARE INTERCEPTION:
        // The middleware processes the SAML response here.
        // If successful, it calls the configured OnAcsCommandResultCreated callback (see ConfigureDynamicSaml2Options).
        return Ok();
    }
}
