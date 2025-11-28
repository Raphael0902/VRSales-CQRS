using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using MassTransit;
using Moq;
using StorIA.Core.Application.Features.Webhooks.Commands;
using StorIA.Core.Application.Features.Webhooks.Queries;
using StorIA.Core.Application.Features.Webhooks.Handlers;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Application.Messages;
using StorIA.Core.Domain.Entities;
using Xunit;

namespace StorIA.Application.Tests.Features.Webhooks.Handlers
{
    public class WebhookDeliveryHandlerTests
    {
        private readonly Mock<IWebhookDeliveryLogRepository> _logRepositoryMock;
        private readonly Mock<IWebhookSubscriptionRepository> _subscriptionRepositoryMock;
        private readonly Mock<IPublishEndpoint> _publishEndpointMock;
        private readonly Mock<IUserResolverService> _userResolverMock;
        private readonly WebhookDeliveryHandler _handler;

        public WebhookDeliveryHandlerTests()
        {
            _logRepositoryMock = new Mock<IWebhookDeliveryLogRepository>();
            _subscriptionRepositoryMock = new Mock<IWebhookSubscriptionRepository>();
            _publishEndpointMock = new Mock<IPublishEndpoint>();
            _userResolverMock = new Mock<IUserResolverService>();
            _handler = new WebhookDeliveryHandler(
                _logRepositoryMock.Object,
                _subscriptionRepositoryMock.Object,
                _publishEndpointMock.Object,
                _userResolverMock.Object);
        }

        // Testes para RedeliverWebhookCommand
        [Fact]
        public async Task Handle_RedeliverWebhook_ShouldPublishNotification_WhenLogAndSubscriptionExist()
        {
            // Arrange
            var tenantId = Guid.NewGuid();
            var deliveryId = Guid.NewGuid();
            var subscriptionId = Guid.NewGuid();
            var command = new RedeliverWebhookCommand { DeliveryId = deliveryId };

            var log = new WebhookDeliveryLog { Id = deliveryId, WebhookSubscriptionId = subscriptionId, RequestBody = "{'event':'test'}" };
            var subscription = new WebhookSubscription { Id = subscriptionId, TenantId = tenantId };

            _logRepositoryMock.Setup(r => r.GetByIdAsync(deliveryId)).ReturnsAsync(log);
            _userResolverMock.Setup(u => u.GetTenantId()).Returns(tenantId);
            _subscriptionRepositoryMock.Setup(r => r.GetByIdAsync(subscriptionId, tenantId)).ReturnsAsync(subscription);

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert
            _publishEndpointMock.Verify(p => p.Publish(
                It.Is<SendWebhookNotification>(n => n.Subscription == subscription && n.Payload == log.RequestBody),
                It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Theory]
        [InlineData("log_not_found")]
        [InlineData("subscription_not_found")]
        public async Task Handle_RedeliverWebhook_ShouldDoNothing_WhenLogOrSubscriptionIsNotFound(string scenario)
        {
            // Arrange
            var tenantId = Guid.NewGuid();
            var deliveryId = Guid.NewGuid();
            var subscriptionId = Guid.NewGuid();
            var command = new RedeliverWebhookCommand { DeliveryId = deliveryId };

            var log = new WebhookDeliveryLog { Id = deliveryId, WebhookSubscriptionId = subscriptionId };

            if (scenario == "log_not_found")
            {
                _logRepositoryMock.Setup(r => r.GetByIdAsync(deliveryId)).ReturnsAsync((WebhookDeliveryLog)null);
            }
            else // subscription_not_found
            {
                _logRepositoryMock.Setup(r => r.GetByIdAsync(deliveryId)).ReturnsAsync(log);
                _userResolverMock.Setup(u => u.GetTenantId()).Returns(tenantId);
                _subscriptionRepositoryMock.Setup(r => r.GetByIdAsync(subscriptionId, tenantId)).ReturnsAsync((WebhookSubscription)null);
            }

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert
            _publishEndpointMock.Verify(p => p.Publish(It.IsAny<SendWebhookNotification>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        // Testes para GetWebhookDeliveryHistoryQuery
        [Fact]
        public async Task Handle_GetDeliveryHistory_ShouldReturnLogsFromRepository()
        {
            // Arrange
            var subscriptionId = Guid.NewGuid();
            var query = new GetWebhookDeliveryHistoryQuery { SubscriptionId = subscriptionId };
            var expectedLogs = new List<WebhookDeliveryLog>
            {
                new WebhookDeliveryLog { Id = Guid.NewGuid(), WebhookSubscriptionId = subscriptionId },
                new WebhookDeliveryLog { Id = Guid.NewGuid(), WebhookSubscriptionId = subscriptionId }
            };

            _logRepositoryMock.Setup(r => r.GetBySubscriptionIdAsync(subscriptionId)).ReturnsAsync(expectedLogs);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().BeEquivalentTo(expectedLogs);
        }

        [Fact]
        public async Task Handle_GetDeliveryHistory_ShouldReturnEmptyList_WhenNoLogsFound()
        {
            // Arrange
            var subscriptionId = Guid.NewGuid();
            var query = new GetWebhookDeliveryHistoryQuery { SubscriptionId = subscriptionId };
            var expectedLogs = new List<WebhookDeliveryLog>();

            _logRepositoryMock.Setup(r => r.GetBySubscriptionIdAsync(subscriptionId)).ReturnsAsync(expectedLogs);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEmpty();
        }
    }
}
