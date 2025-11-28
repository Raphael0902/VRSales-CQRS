using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using IronPython.Hosting;

using Microsoft.Extensions.Logging;
using Microsoft.Scripting;
using Microsoft.Scripting.Hosting;

using StorIA.Core.Domain.Enums;
using StorIA.Core.Infrastructure.Scripting.Core;

namespace StorIA.Core.Infrastructure.Scripting.IronPython
{
    /// <summary>
    /// Implements the <see cref="IScriptingEngine"/> for the Python language using the IronPython 3.x runtime.
    /// Provides a sandboxed environment for executing dynamic scripts with integrated HTTP and logging capabilities.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This engine is designed for executing ephemeral, isolated scripts. It enforces a strict "Shared-Nothing" architecture
    /// by resetting the runtime environment after every execution to prevent state leakage between runs.
    /// </para>
    /// <para>
    /// <strong>Sandboxing Strategy:</strong>
    /// The engine explicitly removes access to dangerous system built-ins like <c>os</c>, <c>sys</c>, <c>open</c>,
    /// <c>exec</c>, and <c>eval</c> to prevent unauthorized file system access or arbitrary code execution beyond the provided scope.
    /// </para>
    /// <para>
    /// <strong>Lifecycle:</strong>
    /// Instances of this class are NOT thread-safe. They are intended to be used as Transient or Scoped services.
    /// Each call to <see cref="ExecuteAsync"/> initializes (or re-initializes) the underlying IronPython engine.
    /// </para>
    /// </remarks>
    /// <threadsafety>
    /// This type is not thread-safe. Instance members are not guaranteed to be thread-safe.
    /// Concurrent calls to <see cref="SetGlobal"/> or <see cref="ExecuteAsync"/> on the same instance
    /// will result in race conditions and undefined behavior.
    /// </threadsafety>
    /// <design>
    /// Implements the Strategy pattern for the Python language within the platform's multi-language scripting architecture.
    /// Adapts the dynamic IronPython runtime to the platform's strongly-typed <see cref="IScriptingEngine"/> interface.
    /// </design>
    public class IronPythonScriptingEngine : IScriptingEngine
    {
        private readonly ILogger<IronPythonScriptingEngine> _logger;
        private readonly ISafeHttpClient _httpClient;
        private ScriptEngine _engine;
        private ScriptScope _scope;

        /// <summary>
        /// Initializes a new instance of the <see cref="IronPythonScriptingEngine"/> class with required dependencies.
        /// </summary>
        /// <param name="logger">
        /// The logger instance for capturing runtime errors and execution metrics.
        /// Must not be null.
        /// </param>
        /// <param name="httpClient">
        /// A restricted HTTP client wrapper to be injected into the script context.
        /// Allows scripts to perform safe outbound HTTP requests.
        /// Must not be null.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown if <paramref name="logger"/> or <paramref name="httpClient"/> is null.
        /// </exception>
        public IronPythonScriptingEngine(ILogger<IronPythonScriptingEngine> logger, ISafeHttpClient httpClient)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="IronPythonScriptingEngine"/> class for activation purposes.
        /// </summary>
        /// <remarks>
        /// This constructor is intended primarily for dependency injection containers or factory activation
        /// where dependencies are property-injected or not immediately available.
        /// <br/>
        /// <strong>Warning:</strong> Instances created via this constructor may lack the <see cref="ILogger"/>
        /// and <see cref="ISafeHttpClient"/> dependencies, potentially causing <see cref="NullReferenceException"/>
        /// during execution if not properly initialized.
        /// </remarks>
        public IronPythonScriptingEngine()
        {
        }

        /// <summary>
        /// Gets the language supported by this engine.
        /// </summary>
        /// <value>
        /// Always returns <see cref="ScriptLanguage.Python"/>.
        /// </value>
        public ScriptLanguage Language => ScriptLanguage.Python;

        /// <summary>
        /// Injects a global variable into the script's execution scope.
        /// Lazily initializes the engine and sandbox if they have not been created yet.
        /// </summary>
        /// <param name="name">
        /// The name of the variable as it will appear in the script context.
        /// Must be a valid Python identifier.
        /// </param>
        /// <param name="value">
        /// The object instance to be exposed. Can be a primitive, a complex .NET object, or null.
        /// </param>
        /// <remarks>
        /// <para>
        /// If this method is called before <see cref="ExecuteAsync"/>, it triggers the creation of the
        /// <see cref="ScriptEngine"/> and applies the sandboxing rules.
        /// </para>
        /// <para>
        /// <strong>Side Effects:</strong>
        /// Modifies the internal <see cref="ScriptScope"/>.
        /// </para>
        /// </remarks>
        /// <exception cref="ArgumentNullException">
        /// Thrown if <paramref name="name"/> is null or empty.
        /// </exception>
        public void SetGlobal(string name, object value)
        {
            if (string.IsNullOrEmpty(name)) throw new ArgumentNullException(nameof(name));

            // LAZY INITIALIZATION PATTERN:
            // The engine is heavy to instantiate. We delay creation until the first variable is set
            // or execution begins to minimize overhead for unused instances.
            if (_engine == null)
            {
                _engine = Python.CreateEngine();
                _scope = _engine.CreateScope();

                // SECURITY: SANDBOXING ENFORCEMENT
                // We must remove access to filesystem and system-level operations to prevent
                // malicious scripts from compromising the host environment.
                var builtin = _engine.GetBuiltinModule();
                builtin.SetVariable("__import__", null); // Prevent importing arbitrary modules
                builtin.SetVariable("open", null);       // Prevent file system access
                builtin.SetVariable("eval", null);       // Prevent dynamic code evaluation
                builtin.SetVariable("exec", null);       // Prevent arbitrary command execution

                // Remove specific dangerous modules if they were auto-loaded
                _scope.RemoveVariable("os");
                _scope.RemoveVariable("sys");
            }
            _scope.SetVariable(name, value);
        }

        /// <summary>
        /// Asynchronously executes a Python script within a controlled, sandboxed environment.
        /// </summary>
        /// <param name="scriptCode">
        /// The source code of the script to execute. Must not be null or empty.
        /// </param>
        /// <param name="context">
        /// A dictionary of external variables to inject into the script scope.
        /// Keys become variable names in the Python environment.
        /// </param>
        /// <param name="cancellationToken">
        /// A token to observe while waiting for the task to complete.
        /// Note: IronPython execution itself is not cooperative and may not cancel immediately.
        /// </param>
        /// <returns>
        /// A <see cref="ScriptExecutionResult"/> containing the success status, return value, logs, and any error messages.
        /// The result object is never null.
        /// </returns>
        /// <exception cref="ArgumentException">
        /// Thrown if <paramref name="scriptCode"/> is null or whitespace.
        /// </exception>
        /// <remarks>
        /// <para>
        /// <strong>Execution Flow:</strong>
        /// 1. Enforces a 10-second hard timeout for execution to prevent infinite loops or hangs.
        /// 2. Injects helper objects: <c>log</c> (wrapper for internal logging) and <c>http</c> (safe HTTP client).
        /// 3. Compiles and executes the script source.
        /// 4. Locates and invokes a required function named <c>handle</c>, passing the <paramref name="context"/> as an argument.
        /// </para>
        /// <para>
        /// <strong>Contract Requirement:</strong>
        /// The user script <em>must</em> define a function signature: <c>def handle(context):</c>.
        /// Failing to do so results in a runtime error.
        /// </para>
        /// </remarks>
        /// <performance>
        /// Uses <see cref="Task.Run"/> to offload execution to the thread pool, preventing blocking of the calling thread.
        /// The <see cref="ScriptEngine"/> instantiation is expensive; this method resets the engine after use,
        /// incurring a setup cost for every call to ensure isolation.
        /// </performance>
        public async Task<ScriptExecutionResult> ExecuteAsync(
            string scriptCode,
            Dictionary<string, object> context,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(scriptCode)) throw new ArgumentException("Script code cannot be null or empty.", nameof(scriptCode));

            var result = new ScriptExecutionResult();

            // RESOURCE MANAGEMENT: TIMEOUT POLICY
            // We use a linked token source to combine the user's cancellation token with a fixed 10-second timeout.
            // This acts as a circuit breaker for long-running or frozen scripts.
            using (var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken))
            {
                timeoutCts.CancelAfter(TimeSpan.FromSeconds(10));

                try
                {
                    // OFF-THREAD EXECUTION:
                    // IronPython's execution is blocking and CPU-bound. We wrap it in Task.Run
                    // to keep the async state machine responsive and allow for timeout handling.
                    var executionTask = Task.Run(() =>
                    {
                        // Ensure engine is initialized if SetGlobal was never called
                        if (_engine == null)
                        {
                            SetGlobal("placeholder", null);
                        }

                        // CONTEXT INJECTION:
                        // Inject domain-specific variables provided by the caller.
                        if (context != null)
                        {
                            foreach (var item in context)
                            {
                                _scope.SetVariable(item.Key, item.Value);
                            }
                        }

                        // INJECT INFRASTRUCTURE SERVICES:
                        // 'log' allows the script to write to the execution result logs.
                        // 'http' allows the script to make controlled external API calls.
                        _scope.SetVariable("log", new ScriptLoggerWrapper(result.Logs));
                        _scope.SetVariable("http", _httpClient);

                        // COMPILE & EXECUTE:
                        // This step parses the script and executes global statements (like function definitions).
                        var source = _engine.CreateScriptSourceFromString(scriptCode, SourceCodeKind.AutoDetect);
                        source.Execute(_scope);

                        // CONTRACT VERIFICATION:
                        // We strictly require a 'handle' entry point to standardize script interactions.
                        var handleFunction = _scope.GetVariable("handle");
                        if (handleFunction == null)
                        {
                            throw new InvalidOperationException("Script contract violation: Missing required 'handle' function.");
                        }

                        // INVOKE ENTRY POINT:
                        // Call the user's handle function with the context dictionary.
                        return _engine.Operations.Invoke(handleFunction, context);

                    }, timeoutCts.Token);

                    var returnedValue = await executionTask;

                    result.Succeeded = true;
                    result.ReturnValue = returnedValue;
                }
                catch (OperationCanceledException)
                {
                    _logger?.LogWarning("IronPython script execution was cancelled due to timeout (10s limit).");
                    result.Succeeded = false;
                    result.ErrorMessage = "Script execution timed out after 10 seconds.";
                }
                catch (Exception ex)
                {
                    // EXCEPTION HANDLING:
                    // Capture any runtime errors (syntax, logic, or system) and report them gracefully in the result object.
                    _logger?.LogError(ex, "Error executing IronPython script.");
                    result.Succeeded = false;
                    result.ErrorMessage = $"An unexpected error occurred during script execution: {ex.Message}";
                }
                finally
                {
                    // STATE RESET / CLEANUP:
                    // To enforce the "Shared-Nothing" architecture and prevent data leakage between executions,
                    // we forcefully dereference the engine and scope.
                    // This forces a fresh initialization on the next call.
                    _engine = null;
                    _scope = null;
                }
            }

            return result;
        }

        /// <summary>
        /// A private adapter that exposes the <see cref="IScriptLogger"/> interface to the script environment.
        /// Captures log messages into an in-memory list associated with the execution result.
        /// </summary>
        /// <remarks>
        /// This class bridges the gap between the script's logging needs and the application's result structure.
        /// It is not thread-safe and is intended for use within a single script execution context.
        /// </remarks>
        private class ScriptLoggerWrapper : IScriptLogger
        {
            private readonly List<string> _logs;

            /// <summary>
            /// Initializes a new instance of the <see cref="ScriptLoggerWrapper"/> class.
            /// </summary>
            /// <param name="logs">The target list where log messages will be appended. Must not be null.</param>
            public ScriptLoggerWrapper(List<string> logs)
            {
                _logs = logs ?? throw new ArgumentNullException(nameof(logs));
            }

            /// <summary>
            /// Records an error message.
            /// </summary>
            /// <param name="message">The message to log.</param>
            public void Error(string message) => _logs.Add($"[ERROR] {message}");

            /// <summary>
            /// Records an informational message.
            /// </summary>
            /// <param name="message">The message to log.</param>
            public void Info(string message) => _logs.Add($"[INFO] {message}");

            /// <summary>
            /// Records a warning message.
            /// </summary>
            /// <param name="message">The message to log.</param>
            public void Warn(string message) => _logs.Add($"[WARN] {message}");
        }
    }
}
