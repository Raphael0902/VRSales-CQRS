using MediatR;

using Microsoft.AspNetCore.Mvc;

using StorIA.Core.Domain.Enums;
using StorIA.Core.Infrastructure.Scripting.Core;

namespace StorIA.Api.Controllers
{
    /// <summary>
    /// Controller for executing server-side scripts dynamically.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This controller exposes the scripting engine (e.g., JavaScript, Python, Lua) to the API.
    /// It allows for ad-hoc script execution within a sandboxed environment.
    /// </para>
    /// </remarks>
    [ApiController]
    [Route("api/scripts")]
    public class ScriptsController : ControllerBase
    {
        private readonly IScriptingFactory _scriptingFactory;
        private readonly ILogger<ScriptsController> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="ScriptsController"/> class.
        /// </summary>
        /// <param name="scriptingFactory">Factory to create language-specific engines.</param>
        /// <param name="logger">Logger instance.</param>
        public ScriptsController(IScriptingFactory scriptingFactory, ILogger<ScriptsController> logger)
        {
            _scriptingFactory = scriptingFactory;
            _logger = logger;
        }

        /// <summary>
        /// Request DTO for script execution.
        /// </summary>
        public class ExecuteScriptRequest
        {
            /// <summary>
            /// The language of the script (JavaScript, Python, Lua).
            /// </summary>
            public ScriptLanguage Language { get; set; }

            /// <summary>
            /// The source code to execute.
            /// </summary>
            public required string Code { get; set; }

            /// <summary>
            /// Key-value pairs to inject as global variables into the script context.
            /// </summary>
            public required Dictionary<string, object> Context { get; set; }
        }

        /// <summary>
        /// Executes a provided script code.
        /// </summary>
        /// <param name="request">The script execution request.</param>
        /// <returns>The execution result (success/failure, output, return value).</returns>
        [HttpPost("execute")]
        public async Task<IActionResult> Execute([FromBody] ExecuteScriptRequest request)
        {
            if (string.IsNullOrEmpty(request.Code))
            {
                return BadRequest("Script code cannot be empty.");
            }

            try
            {
                // ENGINE RESOLUTION:
                // Get the appropriate engine for the requested language.
                var engine = _scriptingFactory.GetEngine(request.Language);

                // EXECUTION:
                // Run the script with a 10-second timeout to prevent infinite loops or resource exhaustion.
                using (var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10)))
                {
                    var result = await engine.ExecuteAsync(request.Code, request.Context ?? new Dictionary<string, object>(), cts.Token);
                    if (result.Succeeded)
                    {
                        return Ok(result);
                    }
                    return BadRequest(result);
                }
            }
            catch (NotSupportedException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error executing script via API.");
                return StatusCode(500, new { message = "An unexpected error occurred." });
            }
        }
    }
}
