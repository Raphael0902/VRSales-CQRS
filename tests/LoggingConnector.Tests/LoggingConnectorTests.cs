using Xunit;
using Moq;
using Microsoft.Extensions.Logging;
using StorIA.Core.Application.Interfaces;
using LoggingConnector;
using System.Threading.Tasks;
using StorIA.Core.Domain.Events;
using System;

namespace LoggingConnector.Tests
{
    public class LoggingConnectorTests
    {
        private readonly Mock<IMessageBroker> _messageBrokerMock;
        private readonly Mock<ILogger<LoggingConnector>> _loggerMock;
        private readonly LoggingConnector _connector;

        public LoggingConnectorTests()
        {
            _messageBrokerMock = new Mock<IMessageBroker>();
            _loggerMock = new Mock<ILogger<LoggingConnector>>();
            _connector = new LoggingConnector(_messageBrokerMock.Object, _loggerMock.Object);
        }

        [Fact]
        public void Constructor_Should_ThrowArgumentNullException_When_MessageBrokerIsNull()
        {
            // Arrange & Act & Assert
            Assert.Throws<ArgumentNullException>("messageBroker", () => new LoggingConnector(null, _loggerMock.Object));
        }

        [Fact]
        public void Constructor_Should_ThrowArgumentNullException_When_LoggerIsNull()
        {
            // Arrange & Act & Assert
            Assert.Throws<ArgumentNullException>("logger", () => new LoggingConnector(_messageBrokerMock.Object, null));
        }

        [Fact]
        public void Properties_Should_ReturnCorrectInitialValues()
        {
            // Assert
            Assert.Equal("LoggingConnector", _connector.Name);
            Assert.Equal("1.0.0", _connector.Version);
            Assert.Equal("A simple connector that logs events to the console.", _connector.Description);
        }

        [Fact]
        public void IsActive_Should_BeFalse_Initially()
        {
            // Assert
            Assert.False(_connector.IsActive);
        }

        [Fact]
        public async Task StartAsync_Should_SubscribeToItemCreatedEvent()
        {
            // Act
            await _connector.StartAsync();

            // Assert
            _messageBrokerMock.Verify(mb => mb.Subscribe<ItemCreatedEvent>(
                "logging-connector",
                It.IsAny<Func<ItemCreatedEvent, Task>>()), Times.Once);
        }

        [Fact]
        public async Task StartAsync_Should_SetIsActiveToTrue()
        {
            // Act
            await _connector.StartAsync();

            // Assert
            Assert.True(_connector.IsActive);
        }

        [Fact]
        public async Task StartAsync_Should_LogInformationMessage()
        {
            // Act
            await _connector.StartAsync();

            // Assert
            VerifyLog(LogLevel.Information, "LoggingConnector started", Times.Once());
        }

        [Fact]
        public async Task StartAsync_Should_NotSetIsActive_When_SubscribeThrows()
        {
            // Arrange
            _messageBrokerMock.Setup(mb => mb.Subscribe<ItemCreatedEvent>(
                It.IsAny<string>(),
                It.IsAny<Func<ItemCreatedEvent, Task>>()))
                .Throws(new InvalidOperationException("Broker failed"));

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => _connector.StartAsync());
            Assert.False(_connector.IsActive);
        }

        // Helper to simplify logger verification
        private void VerifyLog(LogLevel level, string message, Times times)
        {
            _loggerMock.Verify(
                x => x.Log(
                    level,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v != null && v.ToString()!.Contains(message)),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                times);
        }

        [Fact]
        public async Task StopAsync_Should_SetIsActiveToFalse()
        {
            // Arrange
            await _connector.StartAsync(); // Start to set IsActive to true

            // Act
            await _connector.StopAsync();

            // Assert
            Assert.False(_connector.IsActive);
        }

        [Fact]
        public async Task StopAsync_Should_LogInformationMessage()
        {
            // Act
            await _connector.StopAsync();

            // Assert
            VerifyLog(LogLevel.Information, "LoggingConnector stopped", Times.Once());
        }

        [Fact]
        public async Task CheckHealthAsync_Should_ReturnHealthyResult()
        {
            // Act
            var healthCheckResult = await _connector.CheckHealthAsync();

            // Assert
            Assert.True(healthCheckResult.IsHealthy);
            Assert.Equal("LoggingConnector is healthy.", healthCheckResult.Message);
        }

        [Fact]
        public async Task HandleEvent_Should_LogCorrectMessage_When_EventIsReceived()
        {
            // Arrange
            Func<ItemCreatedEvent, Task>? eventHandler = null;
            _messageBrokerMock.Setup(mb => mb.Subscribe(It.IsAny<string>(), It.IsAny<Func<ItemCreatedEvent, Task>>()))
                .Callback<string, Func<ItemCreatedEvent, Task>>((_, handler) => eventHandler = handler);

            await _connector.StartAsync();
            var testEvent = new ItemCreatedEvent(Guid.NewGuid(), Guid.NewGuid(), "Test Item", "SKU123", 10);

            // Act
            Assert.NotNull(eventHandler);
            await eventHandler(testEvent);

            // Assert
            VerifyLog(LogLevel.Information, "Event received by LoggingConnector: ItemCreatedEvent - Item Name: Test Item", Times.Once());
        }

        [Fact]
        public async Task HandleEvent_Should_NotThrow_When_EventIsNull()
        {
            // Arrange
            Func<ItemCreatedEvent, Task>? eventHandler = null;
            _messageBrokerMock.Setup(mb => mb.Subscribe(It.IsAny<string>(), It.IsAny<Func<ItemCreatedEvent, Task>>()))
                .Callback<string, Func<ItemCreatedEvent, Task>>((_, handler) => eventHandler = handler);

            await _connector.StartAsync();

            // Act
            Assert.NotNull(eventHandler);
            var exception = await Record.ExceptionAsync(() => eventHandler(null!));

            // Assert
            Assert.Null(exception);
            VerifyLog(LogLevel.Warning, "Received a null event", Times.Once());
        }

        [Fact]
        public async Task HandleEvent_Should_NotPropagate_LoggerException()
        {
            // Arrange
            Func<ItemCreatedEvent, Task>? eventHandler = null;
            _messageBrokerMock.Setup(mb => mb.Subscribe(It.IsAny<string>(), It.IsAny<Func<ItemCreatedEvent, Task>>()))
                .Callback<string, Func<ItemCreatedEvent, Task>>((_, handler) => eventHandler = handler);

            _loggerMock.Setup(l => l.Log(
                    LogLevel.Information,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v != null && v.ToString()!.Contains("Event received by LoggingConnector")),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()))
                .Throws(new InvalidOperationException("Logger failed"));

            await _connector.StartAsync();
            var testEvent = new ItemCreatedEvent(Guid.NewGuid(), Guid.NewGuid(), "Test Item", "SKU123", 10);

            // Act
            Assert.NotNull(eventHandler);
            var exception = await Record.ExceptionAsync(() => eventHandler(testEvent));

            // Assert
            Assert.Null(exception);
        }
    }
}
