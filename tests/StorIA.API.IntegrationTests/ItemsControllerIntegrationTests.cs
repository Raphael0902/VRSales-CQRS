
using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using Moq;
using StorIA.Core.Application.Commands;
using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Queries;
using Xunit;

namespace StorIA.API.IntegrationTests
{
    public class ItemsControllerIntegrationTests : BaseIntegrationTests
    {
        public ItemsControllerIntegrationTests(IntegrationTestWebAppFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task CreateItem_WithValidCommand_ReturnsCreated()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            var mapperMock = new Mock<IMapper>();
            var newId = Guid.NewGuid();

            mapperMock.Setup(m => m.Map<CreateItemCommand>(It.IsAny<CreateItemRequestDto>())).Returns(new CreateItemCommand());
            mediatorMock.Setup(m => m.Send(It.IsAny<CreateItemCommand>(), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(newId);

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => {
                    services.AddSingleton(mediatorMock.Object);
                    services.AddSingleton(mapperMock.Object);
                });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            var request = new CreateItemRequestDto { Name = "Test Item" };

            // Act
            var response = await PostAsync("/api/v1/Items", request);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        [Fact]
        public async Task GetItemById_WithExistingId_ReturnsOk()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            var itemId = Guid.NewGuid();
            mediatorMock.Setup(m => m.Send(It.Is<GetItemByIdQuery>(q => q.Id == itemId), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(new ItemDto());

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            // Act
            var response = await GetAsync($"/api/v1/Items/{itemId}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task UpdateItem_WithValidCommand_ReturnsNoContent()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            mediatorMock.Setup(m => m.Send(It.IsAny<UpdateItemCommand>(), It.IsAny<CancellationToken>()))
                        .Returns(Task.FromResult(Unit.Value));

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            var request = new UpdateItemRequestDto { Name = "Updated Item" };

            // Act
            var response = await PutAsync($"/api/v1/Items/{Guid.NewGuid()}", request);

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }

        [Fact]
        public async Task DeleteItem_WithExistingId_ReturnsNoContent()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            mediatorMock.Setup(m => m.Send(It.IsAny<DeleteItemCommand>(), It.IsAny<CancellationToken>()))
                        .Returns(Task.FromResult(Unit.Value));

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            // Act
            var response = await DeleteAsync($"/api/v1/Items/{Guid.NewGuid()}");

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }
    }
}

namespace StorIA.Core.Application.Commands
{
    public class CreateItemCommand : IRequest<Guid> { }
    public class UpdateItemCommand : IRequest { public Guid Id { get; set; } public string Name { get; set; } public System.Collections.Generic.Dictionary<string, string> Attributes { get; set; } }
    public class DeleteItemCommand : IRequest { public Guid Id { get; set; } }
}

namespace StorIA.Core.Application.Queries
{
    public class GetItemByIdQuery : IRequest<ItemDto> { public Guid Id { get; set; } }
}

namespace StorIA.Core.Application.DTOs
{
    public class CreateItemRequestDto { public string Name { get; set; } }
    public class UpdateItemRequestDto { public string Name { get; set; } public System.Collections.Generic.Dictionary<string, string> Attributes { get; set; } }
    public class ItemDto { }
}
