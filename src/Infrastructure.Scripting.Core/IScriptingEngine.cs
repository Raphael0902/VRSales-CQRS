using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using StorIA.Core.Domain.Enums;

namespace StorIA.Core.Infrastructure.Scripting.Core
{
    /// <summary>
    /// Defines the contract for a scripting engine capable of executing code in a specific language within a sandboxed environment.
    /// Provides mechanisms for code execution, context injection, and resource management.
    /// </summary>
    /// <remarks>
    /// Implementations of this interface (e.g., for Jint, IronPython) must ensure that execution is sandboxed,
    /// preventing unauthorized access to the host process or system resources.
    /// </remarks>
    public interface IScriptingEngine
    {
        /// <summary>
        /// Gets the language supported by this engine instance.
        /// </summary>
        /// <value>
        /// A <see cref="ScriptLanguage"/> enum value identifying the language (e.g., JavaScript, Python).
        /// </value>
        ScriptLanguage Language { get; }

        /// <summary>
        /// Asynchronously executes a script with the provided context variables.
        /// </summary>
        /// <param name="scriptCode">
        /// The source code of the script to execute. Must not be null or empty.
        /// </param>
        /// <param name="context">
        /// A dictionary of variables to inject into the script's global scope.
        /// Keys represent variable names, and values are the objects to expose.
        /// </param>
        /// <param name="cancellationToken">
        /// A token to monitor for cancellation requests. Implementations should check this token periodically
        /// during execution to allow for graceful termination of long-running scripts.
        /// </param>
        /// <returns>
        /// A task that completes with a <see cref="ScriptExecutionResult"/> containing the execution outcome,
        /// return value, logs, and any errors.
        /// </returns>
        Task<ScriptExecutionResult> ExecuteAsync(
            string scriptCode,
            Dictionary<string, object> context,
            CancellationToken cancellationToken);

        /// <summary>
        /// Registers a global variable or object in the scripting engine's scope, making it accessible to all future executions.
        /// </summary>
        /// <param name="name">
        /// The name of the variable as it will appear in the script.
        /// </param>
        /// <param name="value">
        /// The object instance to expose.
        /// </param>
        /// <remarks>
        /// Use this method to inject host services, proxies, or utilities that should be persistently available
        /// across multiple executions within the same engine instance.
        /// </remarks>
        void SetGlobal(string name, object value);
    }
}
