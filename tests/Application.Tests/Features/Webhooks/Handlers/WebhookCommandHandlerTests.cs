using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using StorIA.Core.Application.Features.Webhooks.Commands;
using StorIA.Core.Application.Features.Webhooks.Handlers;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;
using Xunit;

namespace StorIA.Application.Tests.Features.Webhooks.Handlers
{
    public class WebhookCommandHandlerTests
    {
        private readonly Mock<IWebhookSubscriptionRepository> _repositoryMock;
        private readonly Mock<IUserResolverService> _userResolverMock;
        private readonly WebhookCommandHandler _handler;

        public WebhookCommandHandlerTests()
        {
            _repositoryMock = new Mock<IWebhookSubscriptionRepository>();
            _userResolverMock = new Mock<IUserResolverService>();
            _handler = new WebhookCommandHandler(_repositoryMock.Object, _userResolverMock.Object);
        }

        // Testes para CreateWebhookSubscriptionCommand
        [Fact]
        public async Task Handle_CreateWebhook_ShouldCreateAndReturnSubscription_WhenRequestIsValid()
        {
            // Arrange
            var tenantId = Guid.NewGuid();
            var command = new CreateWebhookSubscriptionCommand
            {
                EventType = "order.created",
                TargetUrl = "https://example.com/webhook"
            };

            _userResolverMock.Setup(u => u.GetTenantId()).Returns(tenantId);

            WebhookSubscription createdSubscription = null;
            _repositoryMock.Setup(r => r.CreateAsync(It.IsAny<WebhookSubscription>()))
                .Callback<WebhookSubscription>(sub => createdSubscription = sub)
                .Returns(Task.CompletedTask);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            _userResolverMock.Verify(u => u.GetTenantId(), Times.Once);

            createdSubscription.Should().NotBeNull();
            createdSubscription.TenantId.Should().Be(tenantId);
            createdSubscription.EventType.Should().Be(command.EventType);
            createdSubscription.TargetUrl.Should().Be(command.TargetUrl);
            createdSubscription.IsActive.Should().BeTrue();
            createdSubscription.Secret.Should().NotBeNullOrWhiteSpace();

            _repositoryMock.Verify(r => r.CreateAsync(createdSubscription), Times.Once);

            result.Should().Be(createdSubscription);
        }

        [Fact]
        public async Task Handle_CreateWebhook_ShouldUseEmptyGuidForTenantId_WhenResolverReturnsEmpty()
        {
            // Arrange
            var command = new CreateWebhookSubscriptionCommand
            {
                EventType = "user.deleted",
                TargetUrl = "https://internal.system/webhook"
            };

            _userResolverMock.Setup(u => u.GetTenantId()).Returns(Guid.Empty);

            WebhookSubscription createdSubscription = null;
            _repositoryMock.Setup(r => r.CreateAsync(It.IsAny<WebhookSubscription>()))
                .Callback<WebhookSubscription>(sub => createdSubscription = sub)
                .Returns(Task.CompletedTask);

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert
            createdSubscription.Should().NotBeNull();
            createdSubscription.TenantId.Should().Be(Guid.Empty);
        }

        // Testes para DeleteWebhookSubscriptionCommand
        [Fact]
        public async Task Handle_DeleteWebhook_ShouldCallRepositoryWithCorrectParameters()
        {
            // Arrange
            var tenantId = Guid.NewGuid();
            var webhookId = Guid.NewGuid();
            var command = new DeleteWebhookSubscriptionCommand { Id = webhookId };

            _userResolverMock.Setup(u => u.GetTenantId()).Returns(tenantId);
            _repositoryMock.Setup(r => r.DeleteAsync(webhookId, tenantId)).Returns(Task.CompletedTask);

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert
            _userResolverMock.Verify(u => u.GetTenantId(), Times.Once);
            _repositoryMock.Verify(r => r.DeleteAsync(webhookId, tenantId), Times.Once);
        }
    }
}
