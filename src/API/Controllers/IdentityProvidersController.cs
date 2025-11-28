using System;
using System.Threading.Tasks;

using MediatR;

using Microsoft.AspNetCore.Mvc;

using StorIA.Core.Application.Features.IdentityProviders.Commands;
using StorIA.Core.Application.Features.IdentityProviders.Queries;

namespace StorIA.Api.Controllers;

/// <summary>
/// Controller for managing external Identity Provider (IdP) configurations (SAML, OIDC).
/// </summary>
[ApiController]
[Route("api/v1/identity-providers")]
public class IdentityProvidersController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>
    /// Initializes a new instance of the <see cref="IdentityProvidersController"/> class.
    /// </summary>
    /// <param name="mediator">The MediatR instance.</param>
    public IdentityProvidersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Registers a new Identity Provider configuration.
    /// </summary>
    /// <param name="command">The creation command containing IdP details.</param>
    /// <returns>The ID of the created IdP.</returns>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateIdentityProviderCommand command)
    {
        var id = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    /// <summary>
    /// Updates an existing Identity Provider configuration.
    /// </summary>
    /// <param name="id">The IdP ID.</param>
    /// <param name="command">The update command.</param>
    /// <returns>No Content.</returns>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateIdentityProviderCommand command)
    {
        if (id != command.Id)
        {
            return BadRequest();
        }
        await _mediator.Send(command);
        return NoContent();
    }

    /// <summary>
    /// Retrieves an Identity Provider by its ID.
    /// </summary>
    /// <param name="id">The IdP ID.</param>
    /// <returns>The IdP details.</returns>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var provider = await _mediator.Send(new GetIdentityProviderByIdQuery { Id = id });
        return Ok(provider);
    }

    /// <summary>
    /// Lists all registered Identity Providers.
    /// </summary>
    /// <returns>A list of IdP configurations.</returns>
    [HttpGet]
    public async Task<IActionResult> List()
    {
        var providers = await _mediator.Send(new ListIdentityProvidersQuery());
        return Ok(providers);
    }
}
