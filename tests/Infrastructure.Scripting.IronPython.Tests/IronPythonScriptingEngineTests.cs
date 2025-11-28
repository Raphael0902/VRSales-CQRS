using Xunit;
using Moq;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using StorIA.Core.Infrastructure.Scripting.Core;
using StorIA.Core.Infrastructure.Scripting.IronPython;

namespace Infrastructure.Scripting.IronPython.Tests
{
    public class IronPythonScriptingEngineTests
    {
        private readonly Mock<ILogger<IronPythonScriptingEngine>> _mockLogger;
        private readonly Mock<ISafeHttpClient> _mockHttpClient;

        public IronPythonScriptingEngineTests()
        {
            _mockLogger = new Mock<ILogger<IronPythonScriptingEngine>>();
            _mockHttpClient = new Mock<ISafeHttpClient>();
        }

        private IronPythonScriptingEngine CreateEngine()
        {
            return new IronPythonScriptingEngine(_mockLogger.Object, _mockHttpClient.Object);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldSucceed_AndReturnExpectedValue()
        {
            // Arrange
            var engine = CreateEngine();
            var script = "def handle(context):\n    return 42";
            var context = new Dictionary<string, object>();

            // Act
            var result = await engine.ExecuteAsync(script, context, CancellationToken.None);

            // Assert
            result.Succeeded.Should().BeTrue();
            result.ReturnValue.Should().Be(42);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldPassContextToHandleFunction_AndUseIt()
        {
            // Arrange
            var engine = CreateEngine();
            var script = "def handle(context):\n    x = int(context['x'])\n    y = int(context['y'])\n    return x + y";
            var context = new Dictionary<string, object> { { "x", 10 }, { "y", 20 } };

            // Act
            var result = await engine.ExecuteAsync(script, context, CancellationToken.None);

            // Assert
            result.Succeeded.Should().BeTrue();
            result.ReturnValue.Should().Be(30);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldSetGlobalAndBeAccessibleInScript()
        {
            // Arrange
            var engine = CreateEngine();
            var script = "def handle(context):\n    return my_global";
            engine.SetGlobal("my_global", "hello from global");
            var context = new Dictionary<string, object>();

            // Act
            var result = await engine.ExecuteAsync(script, context, CancellationToken.None);

            // Assert
            result.Succeeded.Should().BeTrue();
            result.ReturnValue.Should().Be("hello from global");
        }

        [Theory]
        [InlineData("import os")]
        [InlineData("import sys")]
        [InlineData("__import__('os')")]
        [InlineData("open('file.txt', 'w')")]
        [InlineData("eval('1+1')")]
        [InlineData("exec('a=1')")]
        public async Task ExecuteAsync_ShouldFail_WhenTryingToUseDangerousBuiltins(string dangerousCode)
        {
            // Arrange
            var engine = CreateEngine();
            var script = $"def handle(context):\n  {dangerousCode}";
            var context = new Dictionary<string, object>();

            // Act
            var result = await engine.ExecuteAsync(script, context, CancellationToken.None);

            // Assert
            result.Succeeded.Should().BeFalse();
            result.ErrorMessage.Should().Match("*is not callable*");
        }

        [Fact]
        public async Task ExecuteAsync_ShouldInjectLogger_AndCaptureLogs()
        {
            // Arrange
            var engine = CreateEngine();
            var script = "def handle(context):\n    log.Info('info')\n    log.Warn('warn')\n    log.Error('error')";
            var context = new Dictionary<string, object>();

            // Act
            var result = await engine.ExecuteAsync(script, context, CancellationToken.None);

            // Assert
            result.Succeeded.Should().BeTrue();
            result.Logs.Should().ContainInOrder("[INFO] info", "[WARN] warn", "[ERROR] error");
        }

        [Fact]
        public async Task ExecuteAsync_ShouldFail_WhenScriptHasSyntaxError()
        {
            // Arrange
            var engine = CreateEngine();
            var script = "def handle(context):\n  return 1 +";
            var context = new Dictionary<string, object>();

            // Act
            var result = await engine.ExecuteAsync(script, context, CancellationToken.None);

            // Assert
            result.Succeeded.Should().BeFalse();
            result.ErrorMessage.Should().Contain("invalid syntax");
        }

        [Fact]
        public async Task ExecuteAsync_ShouldFail_WhenScriptThrowsRuntimeException()
        {
            // Arrange
            var engine = CreateEngine();
            var script = "def handle(context):\n  raise ValueError('Something went wrong')";
            var context = new Dictionary<string, object>();

            // Act
            var result = await engine.ExecuteAsync(script, context, CancellationToken.None);

            // Assert
            result.Succeeded.Should().BeFalse();
            result.ErrorMessage.Should().Contain("Something went wrong");
        }

        [Fact]
        public async Task ExecuteAsync_ShouldFail_WhenHandleFunctionIsMissing()
        {
            // Arrange
            var engine = CreateEngine();
            var script = "def not_handle(context):\n  return 1";
            var context = new Dictionary<string, object>();

            // Act
            var result = await engine.ExecuteAsync(script, context, CancellationToken.None);

            // Assert
            result.Succeeded.Should().BeFalse();
            result.ErrorMessage.Should().Contain("has no attribute 'handle'");
        }

        [Fact]
        public async Task ExecuteAsync_ShouldIsolateState_BetweenExecutions()
        {
            // Arrange
            // Use the *same* engine instance to ensure state is reset between calls.
            var engine = CreateEngine();
            var script_set_global = "my_var = 123\ndef handle(context):\n  pass";
            var script_get_global = "def handle(context):\n  return my_var";
            var ctx = new Dictionary<string, object>();

            // Act
            // Run the first script. Its state should be discarded.
            await engine.ExecuteAsync(script_set_global, ctx, CancellationToken.None);
            // Run the second script. It should not have access to my_var.
            var finalResult = await engine.ExecuteAsync(script_get_global, ctx, CancellationToken.None);

            // Assert
            finalResult.Succeeded.Should().BeFalse();
            finalResult.ErrorMessage.Should().Contain("is not defined");
        }
    }
}
