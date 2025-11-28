using System;
using System.Collections.Generic;
using System.Reflection;
using System.Security.Authentication;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Infrastructure.Scripting.Core.Tests.Doubles;
using MediatR;
using Microsoft.Extensions.Logging;
using Moq;
using StorIA.Core.Infrastructure.Scripting.Core;
using StorIA.Core.Infrastructure.Scripting.Core.Proxies;
using Xunit;

namespace Infrastructure.Scripting.Core.Tests.Proxies
{
    public class SecureSdkProxyTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly Mock<ISafeHttpClient> _httpClientMock;
        private readonly Mock<ILogger> _loggerMock;

        public SecureSdkProxyTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _httpClientMock = new Mock<ISafeHttpClient>();
            _loggerMock = new Mock<ILogger>();
        }

        private static void InjectTestMediatorTypes()
        {
            // This is a workaround to force the static type cache to initialize and then add our test types.
            var proxyInstance = new SecureSdkProxy(new Mock<IMediator>().Object, new Mock<ISafeHttpClient>().Object, new Mock<ILogger>().Object, ManifestBuilder.Create());
            var field = typeof(SecureSdkProxy).GetField("_mediatorRequestTypes", BindingFlags.NonPublic | BindingFlags.Static);
            var dictionary = (IDictionary<string, Type>)field?.GetValue(null);
            if (dictionary != null)
            {
                dictionary[nameof(MockCommand)] = typeof(MockCommand);
                dictionary[nameof(MockQuery)] = typeof(MockQuery);
            }
        }

        [Fact]
        public async Task dispatch_WhenCommandIsInPermissions_ShouldSucceed()
        {
            // Arrange
            InjectTestMediatorTypes();
            var manifest = ManifestBuilder.Create(commands: new List<string> { "MockCommand" });
            var proxy = new SecureSdkProxy(_mediatorMock.Object, _httpClientMock.Object, _loggerMock.Object, manifest);
            var payload = new { Data = "test" };

            _mediatorMock.Setup(m => m.Send(It.Is<object>(o => o is MockCommand), It.IsAny<CancellationToken>()))
                         .ReturnsAsync(new MockCommandResult { Success = true });

            // Act
            var result = await proxy.dispatch("MockCommand", payload);

            // Assert
            result.Should().NotBeNull();
            var commandResult = result as MockCommandResult;
            commandResult!.Success.Should().BeTrue();
            _mediatorMock.Verify(m => m.Send(It.Is<object>(o => o is MockCommand && ((MockCommand)o).Data == "test"), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task dispatch_WhenCommandIsNotInPermissions_ShouldThrowAuthenticationException()
        {
            // Arrange
            InjectTestMediatorTypes();
            var manifest = ManifestBuilder.Create(commands: new List<string> { "SomeOtherCommand" });
            var proxy = new SecureSdkProxy(_mediatorMock.Object, _httpClientMock.Object, _loggerMock.Object, manifest);
            var payload = new { Data = "test" };

            // Act
            Func<Task> act = async () => await proxy.dispatch("MockCommand", payload);

            // Assert
            await act.Should().ThrowAsync<AuthenticationException>()
                .WithMessage("Plugin 'test-plugin' does not have permission to execute 'MockCommand'.");
        }

        [Fact]
        public async Task execute_WhenQueryIsInPermissions_ShouldSucceed()
        {
            // Arrange
            InjectTestMediatorTypes();
            var manifest = ManifestBuilder.Create(queries: new List<string> { "MockQuery" });
            var proxy = new SecureSdkProxy(_mediatorMock.Object, _httpClientMock.Object, _loggerMock.Object, manifest);
            var payload = new { Id = 123 };

            _mediatorMock.Setup(m => m.Send(It.Is<object>(o => o is MockQuery), It.IsAny<CancellationToken>()))
                         .ReturnsAsync(new MockQueryResult { ResultData = "Success" });

            // Act
            var result = await proxy.execute("MockQuery", payload);

            // Assert
            result.Should().NotBeNull();
            var queryResult = result as MockQueryResult;
            queryResult!.ResultData.Should().Be("Success");
            _mediatorMock.Verify(m => m.Send(It.Is<object>(o => o is MockQuery && ((MockQuery)o).Id == 123), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task execute_WhenQueryIsNotInPermissions_ShouldThrowAuthenticationException()
        {
            // Arrange
            InjectTestMediatorTypes();
            var manifest = ManifestBuilder.Create(queries: new List<string> { "SomeOtherQuery" });
            var proxy = new SecureSdkProxy(_mediatorMock.Object, _httpClientMock.Object, _loggerMock.Object, manifest);
            var payload = new { Id = 123 };

            // Act
            Func<Task> act = async () => await proxy.execute("MockQuery", payload);

            // Assert
            await act.Should().ThrowAsync<AuthenticationException>()
                .WithMessage("Plugin 'test-plugin' does not have permission to execute 'MockQuery'.");
        }

        [Fact]
        public async Task get_WhenUrlIsAllowed_ShouldSucceed()
        {
            // Arrange
            InjectTestMediatorTypes();
            var manifest = ManifestBuilder.Create(egress: new List<string> { "https://api.example.com" });
            var proxy = new SecureSdkProxy(_mediatorMock.Object, _httpClientMock.Object, _loggerMock.Object, manifest);

            _httpClientMock.Setup(h => h.GetAsync("https://api.example.com", manifest.Permissions.Egress))
                           .ReturnsAsync("OK");

            // Act
            var result = await proxy.get("https://api.example.com");

            // Assert
            result.Should().Be("OK");
        }

        [Fact]
        public async Task post_WhenUrlIsAllowed_ShouldSucceed()
        {
            // Arrange
            InjectTestMediatorTypes();
            var manifest = ManifestBuilder.Create(egress: new List<string> { "https://api.example.com" });
            var proxy = new SecureSdkProxy(_mediatorMock.Object, _httpClientMock.Object, _loggerMock.Object, manifest);

            _httpClientMock.Setup(h => h.PostAsync("https://api.example.com", "data", manifest.Permissions.Egress))
                           .ReturnsAsync("Created");

            // Act
            var result = await proxy.post("https://api.example.com", "data");

            // Assert
            result.Should().Be("Created");
        }

        [Fact]
        public async Task dispatch_WithNonExistentCommand_ShouldThrowInvalidOperationException()
        {
            // Arrange
            InjectTestMediatorTypes();
            var manifest = ManifestBuilder.Create(commands: new List<string> { "NonExistentCommand" });
            var proxy = new SecureSdkProxy(_mediatorMock.Object, _httpClientMock.Object, _loggerMock.Object, manifest);
            var payload = new { };

            // Act
            Func<Task> act = async () => await proxy.dispatch("NonExistentCommand", payload);

            // Assert
            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("MediatR request 'NonExistentCommand' not found or is not a valid request type.");
        }

        [Fact]
        public async Task dispatch_WhenMediatorThrowsException_ShouldLogAndRethrow()
        {
            // Arrange
            InjectTestMediatorTypes();
            var manifest = ManifestBuilder.Create(commands: new List<string> { "MockCommand" });
            var proxy = new SecureSdkProxy(_mediatorMock.Object, _httpClientMock.Object, _loggerMock.Object, manifest);
            var payload = new { Data = "test" };
            var exception = new InvalidOperationException("Mediator failed");

            _mediatorMock.Setup(m => m.Send(It.Is<object>(o => o is MockCommand), It.IsAny<CancellationToken>()))
                         .ThrowsAsync(exception);

            // Act
            Func<Task> act = async () => await proxy.dispatch("MockCommand", payload);

            // Assert
            await act.Should().ThrowAsync<InvalidOperationException>().Where(e => e == exception);

            _loggerMock.Verify(
                x => x.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Error dispatching MediatR request 'MockCommand' for plugin 'test-plugin'.")),
                    exception,
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.Once);
        }

        [Fact]
        public void info_ShouldCallLoggerWithCorrectInformation()
        {
            // Arrange
            InjectTestMediatorTypes();
            var manifest = ManifestBuilder.Create();
            var proxy = new SecureSdkProxy(_mediatorMock.Object, _httpClientMock.Object, _loggerMock.Object, manifest);
            var message = "This is a test log message.";

            // Act
            proxy.info(message);

            // Assert
            _loggerMock.Verify(
                x => x.Log(
                    LogLevel.Information,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString() == $"Plugin 'test-plugin': {message}"),
                    null,
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.Once);
        }
    }
}
