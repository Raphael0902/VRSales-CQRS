using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using Jint;
using Jint.Runtime;

using StorIA.Core.Application.Interfaces;

namespace StorIA.Infrastructure.Scripting
{
    /// <summary>
    /// Implements the <see cref="IScriptExecutionService"/> using the Jint JavaScript engine.
    /// Allows secure, sandboxed execution of user-defined scripts.
    /// </summary>
    public class JintScriptExecutionService : IScriptExecutionService
    {
        /// <summary>
        /// Executes a JavaScript snippet within a constrained environment.
        /// </summary>
        /// <param name="scriptContent">The source code of the script.</param>
        /// <param name="context">A dictionary of objects to expose to the script as global variables.</param>
        /// <returns>The result of the script execution (last evaluated statement).</returns>
        /// <exception cref="Exception">Thrown on execution errors, timeouts, or memory limits.</exception>
        /// <remarks>
        /// <para>
        /// <b>Sandboxing:</b>
        /// <list type="bullet">
        /// <item><b>Timeout:</b> 2 seconds.</item>
        /// <item><b>Memory:</b> 4 MB limit.</item>
        /// <item><b>Statements:</b> Max 1000 statements to prevent infinite loops.</item>
        /// </list>
        /// </para>
        /// </remarks>
        public Task<object> ExecuteScriptAsync(string scriptContent, Dictionary<string, object> context)
        {
            var engine = new Engine(options =>
            {
                // Security Constraints
                options.TimeoutInterval(TimeSpan.FromSeconds(2));
                options.LimitMemory(4_000_000);
                options.MaxStatements(1000);
            });

            // Inject context
            foreach (var kvp in context)
            {
                engine.SetValue(kvp.Key, kvp.Value);
            }

            try
            {
                var result = engine.Evaluate(scriptContent);
                var resultObject = result.ToObject();

                return Task.FromResult(resultObject ?? new object());
            }
            catch (JavaScriptException ex)
            {
                throw new Exception($"Script execution failed: {ex.Message}");
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred during script execution: {ex.Message}");
            }
        }
    }
}
