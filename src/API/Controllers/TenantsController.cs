using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Features.Tenants.Commands;
using StorIA.Core.Application.Features.Tenants.Queries;
using StorIA.Core.Application.Tenants.Commands;

namespace StorIA.Api.Controllers;

/// <summary>
/// Controller for managing multi-tenancy configurations and tenant lifecycle.
/// </summary>
[ApiController]
[Route("api/v1/[controller]")]
[ApiVersion("1.0")]
[Produces("application/json")]
public class TenantsController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>
    /// Initializes a new instance of the <see cref="TenantsController"/> class.
    /// </summary>
    /// <param name="mediator">The MediatR instance.</param>
    public TenantsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Creates a new tenant in the platform.
    /// </summary>
    /// <param name="request">The tenant creation request.</param>
    /// <returns>The ID of the newly created tenant.</returns>
    /// <response code="201">Tenant successfully created.</response>
    [HttpPost]
    [ProducesResponseType(typeof(object), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateTenant([FromBody] CreateTenantRequest request)
    {
        var command = new CreateTenantCommand(request.Name);
        var tenantId = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetTenantById), new { id = tenantId }, new { id = tenantId });
    }

    /// <summary>
    /// Retrieves a list of all registered tenants.
    /// </summary>
    /// <returns>A collection of tenant DTOs.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<TenantDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllTenants()
    {
        var query = new GetAllTenantsQuery();
        var tenants = await _mediator.Send(query);
        return Ok(tenants);
    }

    /// <summary>
    /// Retrieves details for a specific tenant.
    /// </summary>
    /// <param name="id">The tenant's unique identifier.</param>
    /// <returns>The tenant details.</returns>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(TenantDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTenantById(Guid id)
    {
        var query = new GetTenantByIdQuery { Id = id };
        var tenant = await _mediator.Send(query);
        return tenant != null ? Ok(tenant) : NotFound();
    }

    /// <summary>
    /// Assigns or updates the home region for a tenant.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The home region determines the physical location where the tenant's data resides.
    /// Changing this may have data migration implications.
    /// </para>
    /// </remarks>
    /// <param name="id">The tenant ID.</param>
    /// <param name="request">The request containing the new home region code.</param>
    /// <returns>No Content.</returns>
    [HttpPut("{id:guid}/home-region")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> AssignHomeRegion(Guid id, [FromBody] AssignHomeRegionRequest request)
    {
        var command = new AssignTenantHomeRegionCommand
        {
            TenantId = id,
            HomeRegion = request.HomeRegion
        };
        await _mediator.Send(command);
        return NoContent();
    }
}

/// <summary>
/// DTO for creating a new tenant.
/// </summary>
/// <param name="Name">The display name of the tenant.</param>
public record CreateTenantRequest(string Name);

/// <summary>
/// DTO for assigning a home region.
/// </summary>
/// <param name="HomeRegion">The region code (e.g., "us-east-1", "eu-central-1").</param>
public record AssignHomeRegionRequest(string HomeRegion);
