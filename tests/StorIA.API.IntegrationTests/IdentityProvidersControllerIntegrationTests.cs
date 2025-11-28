
using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Moq;
using StorIA.Core.Application.Features.IdentityProviders.Commands;
using StorIA.Core.Application.Features.IdentityProviders.Queries;
using Xunit;

namespace StorIA.API.IntegrationTests
{
    public class IdentityProvidersControllerIntegrationTests : BaseIntegrationTests
    {
        public IdentityProvidersControllerIntegrationTests(IntegrationTestWebAppFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task Create_WithValidCommand_ReturnsCreated()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            var newId = Guid.NewGuid();
            mediatorMock.Setup(m => m.Send(It.IsAny<CreateIdentityProviderCommand>(), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(newId);

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            var command = new CreateIdentityProviderCommand { Name = "Test OIDC" };

            // Act
            var response = await PostAsync("/api/v1/identity-providers", command);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        [Fact]
        public async Task GetById_WithExistingId_ReturnsOk()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            var providerId = Guid.NewGuid();
            mediatorMock.Setup(m => m.Send(It.Is<GetIdentityProviderByIdQuery>(q => q.Id == providerId), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(new IdentityProviderDto());

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            // Act
            var response = await GetAsync($"/api/v1/identity-providers/{providerId}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }
}

namespace StorIA.Core.Application.Features.IdentityProviders.Commands
{
    public class CreateIdentityProviderCommand : IRequest<Guid> { public string Name { get; set; } }
    public class UpdateIdentityProviderCommand : IRequest { public Guid Id { get; set; } }
}

namespace StorIA.Core.Application.Features.IdentityProviders.Queries
{
    public class GetIdentityProviderByIdQuery : IRequest<IdentityProviderDto> { public Guid Id { get; set; } }
    public class ListIdentityProvidersQuery : IRequest<System.Collections.Generic.IEnumerable<IdentityProviderDto>> { }
    public class IdentityProviderDto { }
}
