
using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Moq;
using StorIA.Application.Features.Scripts.Commands;
using StorIA.Application.Features.Scripts.Queries;
using Xunit;

namespace StorIA.API.IntegrationTests
{
    public class HooksControllerIntegrationTests : BaseIntegrationTests
    {
        public HooksControllerIntegrationTests(IntegrationTestWebAppFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task CreateHook_WithValidCommand_ReturnsCreated()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            var newId = Guid.NewGuid();
            mediatorMock.Setup(m => m.Send(It.IsAny<CreateHookCommand>(), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(newId);

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            var command = new CreateHookCommand { Name = "Test Hook" };

            // Act
            var response = await PostAsync("/api/v1/hooks", command);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        [Fact]
        public async Task GetHookById_WithExistingId_ReturnsOk()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            var hookId = Guid.NewGuid();
            mediatorMock.Setup(m => m.Send(It.Is<GetHookByIdQuery>(q => q.Id == hookId), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(new HookDto());

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            // Act
            var response = await GetAsync($"/api/v1/hooks/{hookId}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task DeleteHook_WithExistingId_ReturnsNoContent()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
             mediatorMock.Setup(m => m.Send(It.IsAny<DeleteHookCommand>(), It.IsAny<CancellationToken>()))
                        .Returns(Task.FromResult(Unit.Value));

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            // Act
            var response = await DeleteAsync($"/api/v1/hooks/{Guid.NewGuid()}");

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }
    }
}

namespace StorIA.Application.Features.Scripts.Commands
{
    public class CreateHookCommand : IRequest<Guid> { public string Name { get; set; } }
    public class UpdateHookCommand : IRequest { public Guid Id { get; set; } }
    public class DeleteHookCommand : IRequest { public Guid Id { get; set; } }
}

namespace StorIA.Application.Features.Scripts.Queries
{
    public class GetHookByIdQuery : IRequest<HookDto> { public Guid Id { get; set; } }
    public class GetAllHooksQuery : IRequest<System.Collections.Generic.IEnumerable<HookDto>> { }
    public class HookDto { }
}
