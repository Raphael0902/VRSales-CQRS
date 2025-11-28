
using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Moq;
using StorIA.Application.Features.Webhooks.Commands;
using StorIA.Application.Features.Webhooks.Queries;
using Xunit;

namespace StorIA.API.IntegrationTests
{
    public class WebhooksControllerIntegrationTests : BaseIntegrationTests
    {
        public WebhooksControllerIntegrationTests(IntegrationTestWebAppFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task CreateSubscription_WithValidCommand_ReturnsCreated()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            var subscriptionDto = new WebhookSubscriptionDto { Id = Guid.NewGuid() };
            mediatorMock.Setup(m => m.Send(It.IsAny<CreateWebhookSubscriptionCommand>(), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(subscriptionDto);

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            var command = new CreateWebhookSubscriptionCommand { Url = "https://test.com/hook" };

            // Act
            var response = await PostAsync("/api/v1/webhooks", command);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        [Fact]
        public async Task GetSubscriptionById_WithExistingId_ReturnsOk()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            var subscriptionId = Guid.NewGuid();
            mediatorMock.Setup(m => m.Send(It.Is<GetWebhookSubscriptionByIdQuery>(q => q.Id == subscriptionId), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(new WebhookSubscriptionDto());

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            // Act
            var response = await GetAsync($"/api/v1/webhooks/{subscriptionId}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task DeleteSubscription_WithExistingId_ReturnsNoContent()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            mediatorMock.Setup(m => m.Send(It.IsAny<DeleteWebhookSubscriptionCommand>(), It.IsAny<CancellationToken>()))
                        .Returns(Task.FromResult(Unit.Value));

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            // Act
            var response = await DeleteAsync($"/api/v1/webhooks/{Guid.NewGuid()}");

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }
    }
}

namespace StorIA.Application.Features.Webhooks.Commands
{
    public class CreateWebhookSubscriptionCommand : IRequest<WebhookSubscriptionDto> { public string Url { get; set; } }
    public class DeleteWebhookSubscriptionCommand : IRequest { public Guid Id { get; set; } }
}

namespace StorIA.Application.Features.Webhooks.Queries
{
    public class GetWebhookSubscriptionsQuery : IRequest<System.Collections.Generic.IEnumerable<WebhookSubscriptionDto>> { }
    public class GetWebhookSubscriptionByIdQuery : IRequest<WebhookSubscriptionDto> { public Guid Id { get; set; } }
    public class WebhookSubscriptionDto { public Guid Id { get; set; } }
}
