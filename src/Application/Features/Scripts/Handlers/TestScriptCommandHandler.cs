using System.Threading;
using System.Threading.Tasks;

using MediatR;

using StorIA.Core.Application.Features.Scripts.Commands;
using StorIA.Core.Application.Interfaces;

namespace StorIA.Core.Application.Features.Scripts.Handlers
{
    /// <summary>
    /// Handles the <see cref="TestScriptCommand"/> to execute a script in a sandboxed environment.
    /// </summary>
    /// <remarks>
    /// This handler provides the logic for the "script playground" feature. It takes the
    /// script content and context directly from the command and passes them to the
    /// <see cref="IScriptExecutionService"/> for immediate, sandboxed execution,
    /// returning the result to the caller.
    /// </remarks>
    public class TestScriptCommandHandler : IRequestHandler<TestScriptCommand, object>
    {
        private readonly IScriptExecutionService _scriptExecutionService;

        /// <summary>
        /// Initializes a new instance of the <see cref="TestScriptCommandHandler"/> class.
        /// </summary>
        /// <param name="scriptExecutionService">The service responsible for executing scripts.</param>
        public TestScriptCommandHandler(IScriptExecutionService scriptExecutionService)
        {
            _scriptExecutionService = scriptExecutionService;
        }

        /// <summary>
        /// Handles the test script command.
        /// </summary>
        /// <param name="request">The command containing the script and context to test.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result is the
        /// object returned by the script's execution.
        /// </returns>
        public async Task<object> Handle(TestScriptCommand request, CancellationToken cancellationToken)
        {
            return await _scriptExecutionService.ExecuteScriptAsync(request.ScriptContent, request.Context);
        }
    }
}
