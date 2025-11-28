using System.Collections.Generic;

namespace StorIA.Core.Infrastructure.Scripting.Core
{
    /// <summary>
    /// Represents the outcome of a script execution within a sandboxed engine.
    /// Encapsulates the return value, execution status, and any logs or errors produced.
    /// </summary>
    /// <remarks>
    /// This class is used to transfer state across the boundary between the scripting engine
    /// and the host application. It is designed to be immutable in practice after the
    /// execution completes, though properties are settable for the engine's use.
    /// </remarks>
    public class ScriptExecutionResult
    {
        /// <summary>
        /// Indicates whether the script executed successfully without throwing unhandled exceptions.
        /// </summary>
        /// <value>
        /// <c>true</c> if the script completed normally; otherwise, <c>false</c>.
        /// </value>
        public bool Succeeded { get; set; }

        /// <summary>
        /// The value returned by the script execution, if any.
        /// </summary>
        /// <value>
        /// The result object from the script engine (e.g., the last evaluated expression or an explicit return),
        /// or <c>null</c> if the script produced no result or failed.
        /// </value>
        public object? ReturnValue { get; set; }

        /// <summary>
        /// A collection of log messages emitted by the script during execution.
        /// </summary>
        /// <remarks>
        /// These logs are typically captured from the script's standard output or a dedicated
        /// logging object exposed to the sandbox. They are preserved even if the execution fails.
        /// </remarks>
        /// <value>
        /// A list of string messages. Never <c>null</c>, but may be empty.
        /// </value>
        public List<string> Logs { get; } = new List<string>();

        /// <summary>
        /// The error message associated with a failed execution.
        /// </summary>
        /// <value>
        /// A descriptive string if <see cref="Succeeded"/> is <c>false</c>; otherwise, <c>null</c>.
        /// </value>
        public string? ErrorMessage { get; set; }
    }
}
