using Xunit;
using Moq;
using StorIA.Core.Infrastructure.Consumers;
using StorIA.Core.Application.Interfaces;
using System.Threading.Tasks;
using StorIA.Core.Domain.Events;
using System;
using System.Security.Claims;
using FluentAssertions;
using StorIA.Core.Application.DTOs.Audit;
using System.Threading;
using StorIA.Core.Application.Common.Interfaces;
using StorIA.Core.Domain;

namespace Infrastructure.Tests.Consumers
{
    public class DomainEventAuditConsumerTests
    {
        private readonly Mock<IMessageBroker> _mockMessageBroker;
        private readonly Mock<IPrincipalContext> _mockPrincipalContext;
        private readonly DomainEventAuditConsumer _sut;
        private readonly ClaimsPrincipal _claimsPrincipal;

        public DomainEventAuditConsumerTests()
        {
            _mockMessageBroker = new Mock<IMessageBroker>();
            _mockPrincipalContext = new Mock<IPrincipalContext>();
            _sut = new DomainEventAuditConsumer(_mockMessageBroker.Object, _mockPrincipalContext.Object);

            _claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, "test-user") }));
            _mockPrincipalContext.Setup(p => p.Principal).Returns(_claimsPrincipal);
        }

        private class AuditableTestEvent : IDomainEvent, IAuditEvent
        {
            public Guid EventId { get; } = Guid.NewGuid();
            public DateTime OccurredOn { get; } = DateTime.UtcNow;
            public Guid AggregateId { get; set; } = Guid.NewGuid();
        }

        private class NonAuditableTestEvent : IDomainEvent
        {
            public Guid EventId { get; } = Guid.NewGuid();
            public DateTime OccurredOn { get; } = DateTime.UtcNow;
            public Guid AggregateId { get; set; } = Guid.NewGuid();
        }

        [Fact]
        public async Task Handle_WhenEventIsAuditable_ShouldPublishToMessageBroker()
        {
            // Arrange
            var auditableEvent = new AuditableTestEvent();
            AuditEvent? capturedAuditEvent = null;

            _mockMessageBroker.Setup(m => m.PublishAsync(It.IsAny<AuditEvent>(), "storia.audit.raw", $"audit.{nameof(AuditableTestEvent)}"))
                .Callback<object, string, string>((msg, _, __) => capturedAuditEvent = msg as AuditEvent)
                .Returns(Task.CompletedTask);

            // Act
            await _sut.Handle(auditableEvent, CancellationToken.None);

            // Assert
            _mockMessageBroker.Verify(
                m => m.PublishAsync(It.IsAny<AuditEvent>(), "storia.audit.raw", $"audit.{nameof(AuditableTestEvent)}"),
                Times.Once
            );

            capturedAuditEvent.Should().NotBeNull();
            capturedAuditEvent?.DomainEvent.Should().Be(auditableEvent);
            capturedAuditEvent?.Principal.Should().Be(_claimsPrincipal);
        }

        [Fact]
        public async Task Handle_WhenEventIsNotAuditable_ShouldNotPublishToMessageBroker()
        {
            // Arrange
            var nonAuditableEvent = new NonAuditableTestEvent();

            // Act
            await _sut.Handle(nonAuditableEvent, CancellationToken.None);

            // Assert
            _mockMessageBroker.Verify(
                m => m.PublishAsync(It.IsAny<object>(), It.IsAny<string>(), It.IsAny<string>()),
                Times.Never
            );
        }
    }
}
