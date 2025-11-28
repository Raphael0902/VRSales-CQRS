using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using StorIA.Core.Application.Features.Webhooks.Handlers;
using StorIA.Core.Application.Features.Webhooks.Queries;
using StorIA.Core.Application.Common.Exceptions;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;
using Xunit;

namespace StorIA.Application.Tests.Features.Webhooks.Handlers
{
    public class WebhookQueryHandlerTests
    {
        private readonly Mock<IWebhookSubscriptionRepository> _repositoryMock;
        private readonly Mock<IUserResolverService> _userResolverMock;
        private readonly WebhookQueryHandler _handler;

        public WebhookQueryHandlerTests()
        {
            _repositoryMock = new Mock<IWebhookSubscriptionRepository>();
            _userResolverMock = new Mock<IUserResolverService>();
            _handler = new WebhookQueryHandler(_repositoryMock.Object, _userResolverMock.Object);
        }

        // Testes para GetWebhookSubscriptionByIdQuery
        [Fact]
        public async Task Handle_GetById_ShouldReturnSubscription_WhenFound()
        {
            // Arrange
            var tenantId = Guid.NewGuid();
            var webhookId = Guid.NewGuid();
            var query = new GetWebhookSubscriptionByIdQuery { Id = webhookId };
            var expectedSubscription = new WebhookSubscription { Id = webhookId, TenantId = tenantId };

            _userResolverMock.Setup(u => u.GetTenantId()).Returns(tenantId);
            _repositoryMock.Setup(r => r.GetByIdAsync(webhookId, tenantId)).ReturnsAsync(expectedSubscription);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().Be(expectedSubscription);
            _repositoryMock.Verify(r => r.GetByIdAsync(webhookId, tenantId), Times.Once);
        }

        [Fact]
        public async Task Handle_GetById_ShouldThrowNotFoundException_WhenNotFound()
        {
            // Arrange
            var tenantId = Guid.NewGuid();
            var webhookId = Guid.NewGuid();
            var query = new GetWebhookSubscriptionByIdQuery { Id = webhookId };

            _userResolverMock.Setup(u => u.GetTenantId()).Returns(tenantId);
            _repositoryMock.Setup(r => r.GetByIdAsync(webhookId, tenantId)).ReturnsAsync((WebhookSubscription)null);

            // Act
            Func<Task> act = async () => await _handler.Handle(query, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<NotFoundException>();
        }

        // Testes para GetWebhookSubscriptionsQuery
        [Fact]
        public async Task Handle_ListByTenant_ShouldReturnListOfSubscriptions()
        {
            // Arrange
            var tenantId = Guid.NewGuid();
            var query = new GetWebhookSubscriptionsQuery();
            var expectedSubscriptions = new List<WebhookSubscription>
            {
                new WebhookSubscription { Id = Guid.NewGuid(), TenantId = tenantId },
                new WebhookSubscription { Id = Guid.NewGuid(), TenantId = tenantId }
            };

            _userResolverMock.Setup(u => u.GetTenantId()).Returns(tenantId);
            _repositoryMock.Setup(r => r.ListByTenantAsync(tenantId)).ReturnsAsync(expectedSubscriptions);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().BeEquivalentTo(expectedSubscriptions);
            _repositoryMock.Verify(r => r.ListByTenantAsync(tenantId), Times.Once);
        }

        [Fact]
        public async Task Handle_ListByTenant_ShouldReturnEmptyList_WhenNoSubscriptionsFound()
        {
            // Arrange
            var tenantId = Guid.NewGuid();
            var query = new GetWebhookSubscriptionsQuery();
            var expectedSubscriptions = new List<WebhookSubscription>();

            _userResolverMock.Setup(u => u.GetTenantId()).Returns(tenantId);
            _repositoryMock.Setup(r => r.ListByTenantAsync(tenantId)).ReturnsAsync(expectedSubscriptions);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEmpty();
        }
    }
}
