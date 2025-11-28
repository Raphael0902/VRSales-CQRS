using Xunit;
using Moq;
using StorIA.Infrastructure.MessageBrokers;
using StorIA.Core.Application.Interfaces;
using System.Threading.Tasks;
using FluentAssertions;
using StorIA.Core.Domain.Events;

namespace Infrastructure.Tests.Messaging
{
    public class DistributedEventBusTests
    {
        private readonly Mock<IMessageBroker> _mockMessageBroker;
        private readonly DistributedEventBus _sut;

        public DistributedEventBusTests()
        {
            _mockMessageBroker = new Mock<IMessageBroker>();
            _sut = new DistributedEventBus(_mockMessageBroker.Object);
        }

        [Fact]
        public async Task PublishAsync_Should_Call_MessageBroker_With_Correct_Parameters()
        {
            // Arrange
            var message = new TestEvent { Message = "Hello" };
            var expectedExchange = "storia.events";
            var expectedRoutingKey = nameof(TestEvent);

            // Act
            await _sut.PublishAsync(message);

            // Assert
            _mockMessageBroker.Verify(
                m => m.PublishAsync(
                    message,
                    expectedExchange,
                    expectedRoutingKey
                ),
                Times.Once
            );
        }

        // A simple event class for testing
        private class TestEvent
        {
            public string Message { get; set; } = string.Empty;
        }
    }
}
