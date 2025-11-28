using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using Jint;
using Jint.Runtime;

using Microsoft.Extensions.Logging;

using StorIA.Core.Domain.Enums;
using StorIA.Core.Infrastructure.Scripting.Core;

namespace StorIA.Core.Infrastructure.Scripting.Jint
{
    /// <summary>
    /// Implements the <see cref="IScriptingEngine"/> interface using the Jint JavaScript interpreter.
    /// Provides a sandboxed environment for executing untrusted JavaScript code with strict resource constraints.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This engine is designed to execute user-provided scripts securely. It enforces limits on:
    /// <list type="bullet">
    /// <item><b>Execution Time:</b> Prevents infinite loops (default 10s).</item>
    /// <item><b>Memory Usage:</b> Prevents heap exhaustion (default 16MB).</item>
    /// <item><b>Complexity:</b> Limits the number of executed statements (default 5000).</item>
    /// </list>
    /// </para>
    /// <para>
    /// <b>Lifecycle:</b>
    /// The engine creates a new <see cref="Jint.Engine"/> instance for each call to <see cref="ExecuteAsync"/>
    /// to ensure complete isolation and correct <see cref="CancellationToken"/> handling. However, the
    /// configuration state (like global variables set via <see cref="SetGlobal"/>) is stored in the instance
    /// and injected into each execution.
    /// </para>
    /// </remarks>
    /// <threadsafety>
    /// This class is <b>not thread-safe</b>. It relies on internal mutable state (<c>_sdkProxy</c>) that is
    /// modified via <see cref="SetGlobal"/> and consumed in <see cref="ExecuteAsync"/>. It must be used
    /// in a scoped context (one instance per request) or synchronized externally.
    /// </threadsafety>
    public class JintScriptingEngine : IScriptingEngine
    {
        private readonly ILogger<JintScriptingEngine> _logger;

        // RESERVED: Injected for future HTTP capabilities within the sandbox, currently unused.
        private readonly ISafeHttpClient _httpClient;

        // STATE: Holds the proxy object to be injected into the script context.
        // This makes the class stateful and necessitates the thread-safety warning.
        private object _sdkProxy;

        private readonly TimeSpan _timeout;
        private readonly long _memoryLimit;
        private readonly int _maxStatements;

        /// <summary>
        /// Initializes a new instance of the <see cref="JintScriptingEngine"/> class with default resource limits.
        /// </summary>
        /// <param name="logger">The logger instance for capturing runtime errors and execution logs.</param>
        /// <param name="httpClient">The safe HTTP client for sandboxed network requests (reserved for future use).</param>
        /// <remarks>
        /// Default limits:
        /// <list type="bullet">
        /// <item>Timeout: 10 seconds</item>
        /// <item>Memory: 16 MB</item>
        /// <item>Max Statements: 5000</item>
        /// </list>
        /// </remarks>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="logger"/> is null.</exception>
        public JintScriptingEngine(ILogger<JintScriptingEngine> logger, ISafeHttpClient httpClient)
            : this(logger, httpClient, TimeSpan.FromSeconds(10), 16 * 1024 * 1024, 5000)
        {
        }

        /// <summary>
        /// Internal constructor for testing purposes, allowing custom resource limits.
        /// </summary>
        /// <param name="logger">The logger instance.</param>
        /// <param name="httpClient">The safe HTTP client.</param>
        /// <param name="timeout">The maximum execution duration.</param>
        /// <param name="memoryLimit">The maximum memory allocation in bytes.</param>
        /// <param name="maxStatements">The maximum number of statements to execute.</param>
        internal JintScriptingEngine(ILogger<JintScriptingEngine> logger, ISafeHttpClient httpClient, TimeSpan timeout, long memoryLimit, int maxStatements)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _httpClient = httpClient;
            _timeout = timeout;
            _memoryLimit = memoryLimit;
            _maxStatements = maxStatements;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="JintScriptingEngine"/> class.
        /// </summary>
        /// <remarks>
        /// <para>
        /// <b>WARNING:</b> This parameterless constructor is intended for serialization or framework use only.
        /// It leaves the <see cref="_logger"/> uninitialized, which will cause <see cref="ExecuteAsync"/> to fail.
        /// Use the parameterized constructor for functional instances.
        /// </para>
        /// </remarks>
        public JintScriptingEngine() { }

        /// <summary>
        /// Gets the scripting language supported by this engine.
        /// </summary>
        /// <value>
        /// Always returns <see cref="ScriptLanguage.JavaScript"/>.
        /// </value>
        public ScriptLanguage Language => ScriptLanguage.JavaScript;

        /// <summary>
        /// Configures a global variable to be injected into the script's execution context.
        /// </summary>
        /// <param name="name">The name of the global variable. Specifically checks for "storia".</param>
        /// <param name="value">The value to be assigned to the variable.</param>
        /// <remarks>
        /// Currently, this method only supports setting the "storia" SDK proxy. Other names are ignored.
        /// The value is stored in <c>_sdkProxy</c> and injected during <see cref="ExecuteAsync"/>.
        /// </remarks>
        public void SetGlobal(string name, object value)
        {
            // CONFIG: Store the proxy object to be injected later during execution.
            // This is a specific contract for the 'storia' SDK proxy.
            if (name.Equals("storia", StringComparison.OrdinalIgnoreCase))
            {
                _sdkProxy = value;
            }
        }

        /// <summary>
        /// Executes the provided JavaScript code within a sandboxed environment.
        /// </summary>
        /// <param name="scriptCode">The JavaScript source code to execute. Must not be null or empty.</param>
        /// <param name="context">A dictionary of objects to be exposed to the script as the 'context' global variable.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>
        /// A <see cref="ScriptExecutionResult"/> containing the execution status, return value, logs, and any error messages.
        /// This method guarantees a non-null return value.
        /// </returns>
        /// <remarks>
        /// <para>
        /// <b>Execution Flow:</b>
        /// 1. Creates a pristine <see cref="Jint.Engine"/> with configured resource limits.
        /// 2. Injects 'context', 'log', and the optional 'storia' proxy.
        /// 3. Executes the <paramref name="scriptCode"/>.
        /// 4. Invokes the mandatory 'handle' function defined in the script.
        /// </para>
        /// <para>
        /// <b>Sandboxing:</b>
        /// CLR access is allowed but controlled. Infinite loops are prevented via the <c>Timeout</c> and <c>MaxStatements</c> constraints.
        /// </para>
        /// </remarks>
        /// <exception cref="InvalidOperationException">
        /// Thrown (and caught internally) if the script does not define a 'handle' function.
        /// </exception>
        /// <performance>
        /// Creates a new <see cref="Jint.Engine"/> per call, which incurs allocation overhead.
        /// Optimized for isolation over raw throughput.
        /// </performance>
        public Task<ScriptExecutionResult> ExecuteAsync(
            string scriptCode,
            Dictionary<string, object> context,
            CancellationToken cancellationToken)
        {
            var result = new ScriptExecutionResult();

            try
            {
                // ISOLATION: The engine is created for each execution to ensure the CancellationToken
                // is correctly applied and to prevent state pollution between executions.
                var engine = new Engine(options =>
                {
                    options.AllowClr();
                    options.TimeoutInterval(_timeout);
                    options.MaxStatements(_maxStatements);
                    options.LimitMemory(_memoryLimit);
                    options.CancellationToken(cancellationToken);
                });

                // INJECTION: Expose the context dictionary directly to the script.
                engine.SetValue("context", context);

                // OBSERVABILITY: Wrap the result log list to capture script logs.
                var loggerWrapper = new ScriptLoggerWrapper(result.Logs);
                engine.SetValue("log", loggerWrapper);

                // INJECTION: Inject the stored SDK proxy if it was configured via SetGlobal.
                if (_sdkProxy != null)
                {
                    engine.SetValue("storia", _sdkProxy);
                }

                // EXECUTE: Run the script to define functions and variables.
                engine.Execute(scriptCode);

                // CONTRACT: The script must define a 'handle' entry point.
                var handleFunction = engine.GetValue("handle");
                if (handleFunction.IsUndefined())
                {
                    throw new InvalidOperationException("Script must define a 'handle' function.");
                }

                // INVOKE: Call the entry point with the context.
                var returnedValue = engine.Invoke(handleFunction, context);

                result.Succeeded = true;
                if (!returnedValue.IsUndefined() && !returnedValue.IsNull())
                {
                    result.ReturnValue = returnedValue.ToObject();
                }
            }
            catch (JavaScriptException jsex)
            {
                _logger.LogError(jsex, "Jint script runtime error.");
                result.Succeeded = false;
                // Format the error with line and column for better debugging.
                result.ErrorMessage = $"JavaScript Runtime Error: {jsex.Message} at {jsex.Location.Start.Line}:{jsex.Location.Start.Column}.";
            }
            catch (JintException ex)
            {
                _logger.LogError(ex, "Error executing Jint script.");
                result.Succeeded = false;
                result.ErrorMessage = ex.Message;
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("Jint script execution was cancelled due to timeout.");
                result.Succeeded = false;
                result.ErrorMessage = "Script execution timed out.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred during Jint script execution.");
                result.Succeeded = false;
                result.ErrorMessage = $"An unexpected error occurred: {ex.Message}";
            }
            finally
            {
                // CLEANUP: Reset the proxy to avoid stale state if the instance is (incorrectly) reused.
                _sdkProxy = null;
            }

            return Task.FromResult(result);
        }

        /// <summary>
        /// A simple wrapper to bridge the script's logging calls to the <see cref="ScriptExecutionResult.Logs"/> list.
        /// </summary>
        private class ScriptLoggerWrapper : IScriptLogger
        {
            private readonly List<string> _logs;

            public ScriptLoggerWrapper(List<string> logs) { _logs = logs; }

            public void Error(string message) => _logs.Add($"[ERROR] {message}");
            public void Info(string message) => _logs.Add($"[INFO] {message}");
            public void Warn(string message) => _logs.Add($"[WARN] {message}");
        }
    }
}
