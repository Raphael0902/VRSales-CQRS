using Xunit;
using StorIA.Core.Infrastructure.Scripting.Jint;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System;
using Microsoft.Extensions.Logging.Abstractions;
using StorIA.Core.Infrastructure.Scripting.Core;

namespace Infrastructure.Scripting.Jint.Tests
{
    public class JintScriptingEngineTests
    {
        private JintScriptingEngine _engine;

        public JintScriptingEngineTests()
        {
            // Set default limits for most tests.
            _engine = new JintScriptingEngine(NullLogger<JintScriptingEngine>.Instance, null, TimeSpan.FromSeconds(5), 16 * 1024 * 1024, 5000);
        }

        [Fact]
        public async Task ExecuteAsync_WithSimpleScript_ShouldSucceed()
        {
            // Arrange
            var script = "function handle(context) { return 1; }";
            var context = new Dictionary<string, object>();

            // Act
            var result = await _engine.ExecuteAsync(script, context, CancellationToken.None);

            // Assert
            Assert.True(result.Succeeded);
            Assert.Equal(1, Convert.ToInt32(result.ReturnValue));
        }

        [Fact]
        public async Task ExecuteAsync_WithContextManipulation_ShouldSucceed()
        {
            // Arrange
            var script = "function handle(context) { context.a = context.a + 1; return context; }";
            var context = new Dictionary<string, object> { { "a", 1 } };

            // Act
            var result = await _engine.ExecuteAsync(script, context, CancellationToken.None);

            // Assert
            Assert.True(result.Succeeded);
            var returnedContext = result.ReturnValue as IDictionary<string, object>;
            Assert.NotNull(returnedContext);
            Assert.Equal(2, Convert.ToInt32(returnedContext["a"]));
        }

        [Fact]
        public async Task ExecuteAsync_WithReturnValue_ShouldSucceed()
        {
            // Arrange
            var script = "function handle(context) { return { a: 1, b: 'test' }; }";
            var context = new Dictionary<string, object>();

            // Act
            var result = await _engine.ExecuteAsync(script, context, CancellationToken.None);

            // Assert
            Assert.True(result.Succeeded);
            var returnValue = result.ReturnValue as IDictionary<string, object>;
            Assert.NotNull(returnValue);
            Assert.Equal(1, Convert.ToInt32(returnValue["a"]));
            Assert.Equal("test", returnValue["b"]);
        }

        [Fact]
        public async Task ExecuteAsync_WithLogging_ShouldSucceed()
        {
            // Arrange
            var script = "function handle(context) { log.Info('info'); log.Warn('warn'); log.Error('error'); }";
            var context = new Dictionary<string, object>();

            // Act
            var result = await _engine.ExecuteAsync(script, context, CancellationToken.None);

            // Assert
            Assert.True(result.Succeeded);
            Assert.Equal(3, result.Logs.Count);
            Assert.Contains("[INFO] info", result.Logs);
            Assert.Contains("[WARN] warn", result.Logs);
            Assert.Contains("[ERROR] error", result.Logs);
        }

        [Fact]
        public async Task ExecuteAsync_WithSdkProxy_ShouldSucceed()
        {
            // Arrange
            var sdkProxy = new SecureSdkProxy();
            _engine.SetGlobal("storia", sdkProxy);
            var script = "function handle(context) { return storia.DoSomething(); }";
            var context = new Dictionary<string, object>();

            // Act
            var result = await _engine.ExecuteAsync(script, context, CancellationToken.None);

            // Assert
            Assert.True(result.Succeeded);
            Assert.Equal("did something", result.ReturnValue);
            Assert.True(sdkProxy.DidSomethingCalled);
        }

        [Fact]
        public async Task ExecuteAsync_WithSdkProxy_ShouldResetBetweenExecutions()
        {
            // Arrange
            var sdkProxy = new SecureSdkProxy();
            _engine.SetGlobal("storia", sdkProxy);
            var script1 = "function handle(context) { return storia.DoSomething(); }";
            var script2 = "function handle(context) { return 1; }";
            var context = new Dictionary<string, object>();

            // Act
            await _engine.ExecuteAsync(script1, context, CancellationToken.None);
            var result2 = await _engine.ExecuteAsync(script2, context, CancellationToken.None);


            // Assert
            Assert.True(result2.Succeeded);
        }

        public class SecureSdkProxy
        {
            public bool DidSomethingCalled { get; private set; }
            public string DoSomething()
            {
                DidSomethingCalled = true;
                return "did something";
            }
        }

        [Fact]
        public async Task ExecuteAsync_WithSyntaxError_ShouldFail()
        {
            // Arrange
            var script = "function handle(context) { return 1; ";
            var context = new Dictionary<string, object>();

            // Act
            var result = await _engine.ExecuteAsync(script, context, CancellationToken.None);

            // Assert
            Assert.False(result.Succeeded);
            Assert.NotNull(result.ErrorMessage);
        }

        [Fact]
        public async Task ExecuteAsync_WithThrowingScript_ShouldFail()
        {
            // Arrange
            var script = "function handle(context) { throw 'error'; }";
            var context = new Dictionary<string, object>();

            // Act
            var result = await _engine.ExecuteAsync(script, context, CancellationToken.None);

            // Assert
            Assert.False(result.Succeeded);
            Assert.NotNull(result.ErrorMessage);
        }

        [Fact]
        public async Task ExecuteAsync_WithoutHandleFunction_ShouldFail()
        {
            // Arrange
            var script = "function notHandle(context) { return 1; }";
            var context = new Dictionary<string, object>();

            // Act
            var result = await _engine.ExecuteAsync(script, context, CancellationToken.None);

            // Assert
            Assert.False(result.Succeeded);
            Assert.Equal("An unexpected error occurred: Script must define a 'handle' function.", result.ErrorMessage);
        }

        [Fact]
        public async Task ExecuteAsync_WithTimeout_ShouldFail()
        {
            // Arrange
            // Set a short timeout and a very high statement limit to isolate the timeout functionality.
            _engine = new JintScriptingEngine(NullLogger<JintScriptingEngine>.Instance, null, TimeSpan.FromMilliseconds(100), 16 * 1024 * 1024, int.MaxValue);
            var script = "function handle(context) { while(true) {} }";
            var context = new Dictionary<string, object>();

            // Act
            var result = await _engine.ExecuteAsync(script, context, CancellationToken.None);

            // Assert
            Assert.False(result.Succeeded);
            Assert.Equal("An unexpected error occurred: The operation has timed out.", result.ErrorMessage);
        }

        [Fact]
        public async Task ExecuteAsync_WithMemoryLimit_ShouldFail()
        {
            // Arrange
            var script = "function handle(context) { var a = []; while(true) { a.push(new Array(1000000)); } }";
            var context = new Dictionary<string, object>();

            // Act
            var result = await _engine.ExecuteAsync(script, context, CancellationToken.None);

            // Assert
            Assert.False(result.Succeeded);
            Assert.StartsWith("Script has allocated", result.ErrorMessage);
        }

        [Fact]
        public async Task ExecuteAsync_WithMaxStatements_ShouldFail()
        {
            // Arrange
            var script = "function handle(context) { for(var i = 0; i < 10000; i++) { } }";
            var context = new Dictionary<string, object>();

            // Act
            var result = await _engine.ExecuteAsync(script, context, CancellationToken.None);

            // Assert
            Assert.False(result.Succeeded);
            Assert.Equal("The maximum number of statements executed have been reached.", result.ErrorMessage);
        }

        [Fact]
        public async Task ExecuteAsync_WithClrAccess_ShouldFail()
        {
            // Arrange
            var script = "function handle(context) { var file = System.IO.File.ReadAllText('test.txt'); }";
            var context = new Dictionary<string, object>();

            // Act
            var result = await _engine.ExecuteAsync(script, context, CancellationToken.None);

            // Assert
            Assert.False(result.Succeeded);
            Assert.Contains("Could not find file", result.ErrorMessage);
        }
    }
}
