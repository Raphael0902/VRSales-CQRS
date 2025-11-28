using System;
using System.Threading.Tasks;

using MediatR;

using Microsoft.AspNetCore.Mvc;

using StorIA.Core.Application.Commands.Policy;
using StorIA.Core.Application.Queries.Policy;

namespace StorIA.API.Controllers;

/// <summary>
/// API controller for managing authorization policies (Policy Administration Point - PAP).
/// </summary>
/// <remarks>
/// <para>
/// This controller provides endpoints to Create, Read, Update, and Delete (CRUD) ABAC policies.
/// It also supports publishing policies to the decision point.
/// </para>
/// </remarks>
[ApiController]
[Route("api/v1/policies")]
public class PoliciesController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>
    /// Initializes a new instance of the <see cref="PoliciesController"/> class.
    /// </summary>
    /// <param name="mediator">The MediatR instance.</param>
    public PoliciesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Creates a new authorization policy.
    /// </summary>
    /// <param name="command">The policy creation command.</param>
    /// <returns>The created policy ID.</returns>
    [HttpPost]
    public async Task<IActionResult> CreatePolicy([FromBody] CreatePolicyCommand command)
    {
        var policyId = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetPolicyById), new { id = policyId }, null);
    }

    /// <summary>
    /// Retrieves a policy by its ID.
    /// </summary>
    /// <param name="id">The policy ID.</param>
    /// <returns>The policy definition.</returns>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetPolicyById(Guid id)
    {
        var query = new GetPolicyByIdQuery { Id = id };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Lists all authorization policies.
    /// </summary>
    /// <returns>A collection of policies.</returns>
    [HttpGet]
    public async Task<IActionResult> ListPolicies()
    {
        var query = new ListPoliciesQuery();
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Updates an existing policy definition.
    /// </summary>
    /// <param name="id">The policy ID.</param>
    /// <param name="command">The update command.</param>
    /// <returns>The new version number.</returns>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePolicy(Guid id, [FromBody] UpdatePolicyCommand command)
    {
        if (id != command.Id)
        {
            return BadRequest("ID mismatch between route and body.");
        }
        var newVersion = await _mediator.Send(command);
        return Ok(new { newVersion });
    }

    /// <summary>
    /// Publishes a policy, making it active for evaluation.
    /// </summary>
    /// <param name="id">The policy ID.</param>
    /// <returns>No Content.</returns>
    [HttpPost("{id}/publish")]
    public async Task<IActionResult> PublishPolicy(Guid id)
    {
        var command = new PublishPolicyCommand { Id = id };
        await _mediator.Send(command);
        return NoContent();
    }

    /// <summary>
    /// Deletes a policy.
    /// </summary>
    /// <param name="id">The policy ID.</param>
    /// <returns>No Content.</returns>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePolicy(Guid id)
    {
        var command = new DeletePolicyCommand { Id = id };
        await _mediator.Send(command);
        return NoContent();
    }
}
