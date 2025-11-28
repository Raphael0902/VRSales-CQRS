using System;
using System.Threading.Tasks;

using MediatR;

using Microsoft.AspNetCore.Mvc;

using StorIA.Core.Application.Features.Scripts.Commands;
using StorIA.Core.Application.Features.Scripts.Queries;

namespace StorIA.API.Controllers
{
    /// <summary>
    /// Controller for managing dynamic script hooks.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Script hooks allow users to inject custom logic (JavaScript, Python) into the domain pipeline
    /// (e.g., "before:CreateOrder", "after:UpdateCustomer").
    /// </para>
    /// </remarks>
    [ApiController]
    [Route("api/v1/hooks")]
    public class HooksController : ControllerBase
    {
        private readonly IMediator _mediator;

        /// <summary>
        /// Initializes a new instance of the <see cref="HooksController"/> class.
        /// </summary>
        /// <param name="mediator">The MediatR instance.</param>
        public HooksController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Registers a new script hook.
        /// </summary>
        /// <param name="command">The hook definition (trigger point, script code).</param>
        /// <returns>The ID of the created hook.</returns>
        [HttpPost]
        public async Task<IActionResult> CreateHook([FromBody] CreateHookCommand command)
        {
            var hookId = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetHookById), new { id = hookId }, new { id = hookId });
        }

        /// <summary>
        /// Retrieves a hook definition by ID.
        /// </summary>
        /// <param name="id">The hook ID.</param>
        /// <returns>The hook details.</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetHookById(Guid id)
        {
            var hook = await _mediator.Send(new GetHookByIdQuery { Id = id });
            return hook != null ? Ok(hook) : NotFound();
        }

        /// <summary>
        /// Lists all registered script hooks.
        /// </summary>
        /// <returns>A collection of hooks.</returns>
        [HttpGet]
        public async Task<IActionResult> GetAllHooks()
        {
            var hooks = await _mediator.Send(new GetAllHooksQuery());
            return Ok(hooks);
        }

        /// <summary>
        /// Updates an existing hook's code or trigger.
        /// </summary>
        /// <param name="id">The hook ID.</param>
        /// <param name="command">The update details.</param>
        /// <returns>No Content.</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateHook(Guid id, [FromBody] UpdateHookCommand command)
        {
            if (id != command.Id)
            {
                return BadRequest();
            }
            await _mediator.Send(command);
            return NoContent();
        }

        /// <summary>
        /// Deletes a script hook.
        /// </summary>
        /// <param name="id">The hook ID.</param>
        /// <returns>No Content.</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteHook(Guid id)
        {
            await _mediator.Send(new DeleteHookCommand { Id = id });
            return NoContent();
        }
    }
}
