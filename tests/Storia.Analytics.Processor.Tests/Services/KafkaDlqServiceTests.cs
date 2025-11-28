using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Storia.Analytics.Processor.Services;
using Xunit;
using FluentAssertions;

namespace Storia.Analytics.Processor.Tests.Services
{
    public class KafkaDlqServiceTests
    {
        private readonly Mock<ILogger<KafkaDlqService>> _mockLogger;
        private readonly Mock<IProducer<Null, string>> _mockProducer;
        private readonly TestableKafkaDlqService _dlqService;

        public KafkaDlqServiceTests()
        {
            _mockLogger = new Mock<ILogger<KafkaDlqService>>();
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    {"Kafka:BootstrapServers", "localhost:9092"}
                })
                .Build();

            _mockProducer = new Mock<IProducer<Null, string>>();
            _dlqService = new TestableKafkaDlqService(configuration, _mockLogger.Object, _mockProducer.Object);
        }

        [Fact]
        public async Task PublishAsync_WithMessageAndException_ProducesCorrectlyFormattedMessage()
        {
            // Arrange
            var failedMessage = "{\"key\":\"value\"}";
            var exception = new InvalidOperationException("Test exception");
            Message<Null, string>? capturedMessage = null;

            _mockProducer
                .Setup(p => p.ProduceAsync(
                    "storia.analytics.events.dlq",
                    It.IsAny<Message<Null, string>>(),
                    It.IsAny<CancellationToken>()))
                .Callback<string, Message<Null, string>, CancellationToken>((topic, msg, ct) => capturedMessage = msg)
                .ReturnsAsync(new DeliveryResult<Null, string>());

            // Act
            await _dlqService.PublishAsync(failedMessage, exception);

            // Assert
            _mockProducer.Verify(); // Verifies the setup was invoked

            capturedMessage.Should().NotBeNull();

            using var doc = JsonDocument.Parse(capturedMessage!.Value);
            var root = doc.RootElement;

            root.GetProperty("OriginalMessage").GetString().Should().Be(failedMessage);
            root.GetProperty("ErrorMessage").GetString().Should().Be(exception.Message);
            root.GetProperty("ErrorDetails").GetString().Should().Contain(exception.ToString());
            root.GetProperty("ProcessorService").GetString().Should().Be("Storia.Analytics.Processor");
            root.GetProperty("ErrorTimestamp").GetDateTime().Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        }

        [Fact]
        public async Task PublishAsync_WhenProducerThrows_LogsCriticalError()
        {
            // Arrange
            var failedMessage = "{\"key\":\"value\"}";
            var exception = new InvalidOperationException("Test exception");

            _mockProducer.Setup(p => p.ProduceAsync(It.IsAny<string>(), It.IsAny<Message<Null, string>>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new ProduceException<Null, string>(new Error(ErrorCode.Local_Fail), null));

            // Act
            await _dlqService.PublishAsync(failedMessage, exception);

            // Assert
            _mockLogger.Verify(
                x => x.Log(
                    LogLevel.Critical,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Failed to publish message to the DLQ")),
                    It.IsAny<ProduceException<Null, string>>(),
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.Once);
        }
    }

    /// <summary>
    /// A testable version of the KafkaDlqService that allows injecting a mock IProducer.
    /// This works by overriding the virtual Producer property to return our mock instance.
    /// </summary>
    public class TestableKafkaDlqService : KafkaDlqService
    {
        private readonly IProducer<Null, string> _producer;

        public TestableKafkaDlqService(IConfiguration configuration, ILogger<KafkaDlqService> logger, IProducer<Null, string> producer)
            : base(configuration, logger)
        {
            _producer = producer;
        }

        protected override IProducer<Null, string> Producer => _producer;
    }
}
