
using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Moq;
using StorIA.Core.Application.Features.AttributeMapping.Commands;
using Xunit;

namespace StorIA.API.IntegrationTests
{
    public class AttributeMappingControllerIntegrationTests : BaseIntegrationTests
    {
        public AttributeMappingControllerIntegrationTests(IntegrationTestWebAppFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task CreateAttributeMapping_WithValidCommand_ReturnsCreated()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            var newId = Guid.NewGuid();
            mediatorMock.Setup(m => m.Send(It.IsAny<CreateAttributeMappingCommand>(), default(CancellationToken)))
                        .ReturnsAsync(newId);

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    services.AddSingleton(mediatorMock.Object);
                });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            var command = new CreateAttributeMappingCommand
            {
                SourceClaim = "email",
                DestinationAttribute = "User.Email"
            };

            // Act
            var response = await PostAsync("/api/v1/attribute-mappings", command);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            Assert.Equal($"/api/v1/attribute-mappings?id={newId}", response.Headers.Location.ToString());
        }

        [Fact]
        public async Task CreateAttributeMapping_WithoutAuthorization_ReturnsUnauthorized()
        {
            // Arrange
            var client = _factory.CreateClient();
            var command = new CreateAttributeMappingCommand
            {
                SourceClaim = "email",
                DestinationAttribute = "User.Email"
            };

            // Act
            var response = await PostAsync("/api/v1/attribute-mappings", command);

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task CreateAttributeMapping_WithInvalidCommand_ReturnsBadRequest()
        {
            // The API should have validation middleware that catches this
            // Arrange
            var command = new CreateAttributeMappingCommand
            {
                SourceClaim = "", // Invalid
                DestinationAttribute = "User.Email"
            };

            // Act
            var response = await PostAsync("/api/v1/attribute-mappings", command);

            // Assert
             Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
    }
}
namespace StorIA.Core.Application.Features.AttributeMapping.Commands
{
    public class CreateAttributeMappingCommand : IRequest<Guid>
    {
        public string SourceClaim { get; set; }
        public string DestinationAttribute { get; set; }
    }
}
