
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
    public class WebhookDeliveriesControllerIntegrationTests : BaseIntegrationTests
    {
        public WebhookDeliveriesControllerIntegrationTests(IntegrationTestWebAppFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task GetDeliveryHistory_WithValidId_ReturnsOk()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            mediatorMock.Setup(m => m.Send(It.IsAny<GetWebhookDeliveryHistoryQuery>(), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(new System.Collections.Generic.List<WebhookDeliveryDto>());

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            // Act
            var response = await GetAsync($"/api/v1/webhook-deliveries/{Guid.NewGuid()}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task RedeliverWebhook_WithValidId_ReturnsAccepted()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            mediatorMock.Setup(m => m.Send(It.IsAny<RedeliverWebhookCommand>(), It.IsAny<CancellationToken>()))
                        .Returns(Task.FromResult(Unit.Value));

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            // Act
            var response = await PostAsync($"/api/v1/webhook-deliveries/{Guid.NewGuid()}/redeliver", null);

            // Assert
            Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
        }
    }
}

namespace StorIA.Application.Features.Webhooks.Commands
{
    public class RedeliverWebhookCommand : IRequest { public Guid DeliveryId { get; set; } }
}

namespace StorIA.Application.Features.Webhooks.Queries
{
    public class GetWebhookDeliveryHistoryQuery : IRequest<System.Collections.Generic.IEnumerable<WebhookDeliveryDto>> { public Guid SubscriptionId { get; set; } }
    public class WebhookDeliveryDto { }
}
