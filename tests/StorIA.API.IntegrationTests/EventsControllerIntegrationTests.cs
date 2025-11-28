
using System.Net;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Moq;
using StorIA.Application.Features.Events.Commands;
using Xunit;

namespace StorIA.API.IntegrationTests
{
    public class EventsControllerIntegrationTests : BaseIntegrationTests
    {
        public EventsControllerIntegrationTests(IntegrationTestWebAppFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task IngestEvent_WithValidPayload_ReturnsAccepted()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            mediatorMock.Setup(m => m.Send(It.IsAny<IngestEventCommand>(), It.IsAny<CancellationToken>()))
                        .Returns(Task.FromResult(Unit.Value));

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();

            var payload = new { Data = "Test" };

            // Act
            var response = await PostAsync("/api/v1/events/test.event", payload);

            // Assert
            Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
            mediatorMock.Verify(m => m.Send(It.Is<IngestEventCommand>(c => c.EventType == "test.event"), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task IngestEvent_IsPubliclyAccessible()
        {
            // Arrange
            var client = _factory.CreateClient(); // No auth header
            var payload = new { Data = "Public Event" };

            // Act
            var response = await PostAsync("/api/v1/events/public.event", payload);

            // Assert
            Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
        }
    }
}

namespace StorIA.Application.Features.Events.Commands
{
    public class IngestEventCommand : IRequest
    {
        public string EventType { get; set; }
        public JsonElement Payload { get; set; }
    }
}
