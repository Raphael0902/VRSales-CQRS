using System.Collections.Generic;

using MediatR;

namespace StorIA.Core.Application.Features.Scripts.Commands
{
    /// <summary>
    /// Represents a command to test the execution of a script with a given context.
    /// </summary>
    /// <remarks>
    /// This command is used for a "sandbox" or "playground" feature where developers can
    /// test a script's behavior without saving it or attaching it to a real hook. The handler
    /// will execute the provided script content with the given context object and return the result.
    /// </remarks>
    public class TestScriptCommand : IRequest<object>
    {
        /// <summary>Gets or sets the script source code to be tested.</summary>
        public string ScriptContent { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a dictionary representing the context object that will be
        /// available to the script during execution.
        /// </summary>
        public Dictionary<string, object> Context { get; set; } = new();
    }
}
