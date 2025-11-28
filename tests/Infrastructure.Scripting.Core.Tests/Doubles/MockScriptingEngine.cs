using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using StorIA.Core.Domain.Enums;
using StorIA.Core.Infrastructure.Scripting.Core;

namespace Infrastructure.Scripting.Core.Tests.Doubles
{
    public class MockScriptingEngine : IScriptingEngine
    {
        private readonly Dictionary<string, object> _globals = new();
        public ScriptLanguage Language { get; }

        // Parameterless constructor for Activator.CreateInstance
        public MockScriptingEngine()
        {
            Language = ScriptLanguage.JavaScript; // Default for parameterless instantiation
        }

        public MockScriptingEngine(ScriptLanguage language)
        {
            Language = language;
        }

        public Task<ScriptExecutionResult> ExecuteAsync(string scriptCode, Dictionary<string, object> context, CancellationToken cancellationToken)
        {
            // Simulate a successful execution for testing purposes.
            return Task.FromResult(new ScriptExecutionResult { Succeeded = true, ReturnValue = null });
        }

        public void SetGlobal(string name, object value)
        {
            _globals[name] = value;
        }

        public bool HasGlobal(string name) => _globals.ContainsKey(name);
        public object? GetGlobal(string name) => _globals.TryGetValue(name, out var value) ? value : null;
    }
}
