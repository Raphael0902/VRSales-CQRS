
using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Moq;
using StorIA.Core.Application.Commands;
using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Queries;
using Xunit;

namespace StorIA.API.IntegrationTests
{
    public class SchemasControllerIntegrationTests : BaseIntegrationTests
    {
        public SchemasControllerIntegrationTests(IntegrationTestWebAppFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task GetSchema_WithExistingEntity_ReturnsOk()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            mediatorMock.Setup(m => m.Send(It.IsAny<GetSchemaQuery>(), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(new EntitySchemaDto());

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            // Act
            var response = await GetAsync("/api/v1/schemas/customer");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task CreateField_WithValidRequest_ReturnsCreated()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            var newId = Guid.NewGuid();
            mediatorMock.Setup(m => m.Send(It.IsAny<CreateFieldCommand>(), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(newId);

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            var request = new CreateFieldRequestDto { Name = "CustomField" };

            // Act
            var response = await PostAsync("/api/v1/schemas/customer/fields", request);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        [Fact]
        public async Task DeleteField_WithExistingField_ReturnsNoContent()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            mediatorMock.Setup(m => m.Send(It.IsAny<DeleteFieldCommand>(), It.IsAny<CancellationToken>()))
                        .Returns(Task.FromResult(Unit.Value));

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            // Act
            var response = await DeleteAsync("/api/v1/schemas/customer/fields/CustomField");

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }
    }
}

namespace StorIA.Core.Application.Commands
{
    public class CreateFieldCommand : IRequest<Guid> {
        public CreateFieldCommand(string e, string n, string t, bool i, Guid? p, string o, string v, string d){}
    }
    public class UpdateFieldCommand : IRequest {
        public UpdateFieldCommand(string e, string n, bool i, string o, string v, string d){}
    }
    public class DeleteFieldCommand : IRequest {
        public DeleteFieldCommand(string e, string n){}
    }
}

namespace StorIA.Core.Application.Queries
{
    public class GetSchemaQuery : IRequest<EntitySchemaDto> {
        public GetSchemaQuery(string entityName){}
    }
}

namespace StorIA.Core.Application.DTOs
{
    public class EntitySchemaDto { }
    public class CreateFieldRequestDto {
        public string Name { get; set; }
        public string Type { get; set; }
        public bool IsRequired { get; set; }
        public Guid? ParentId { get; set; }
        public string OptionsJson { get; set; }
        public string ValidationRegex { get; set; }
        public string DefaultValue { get; set; }
    }
    public class UpdateFieldRequestDto {
        public bool IsRequired { get; set; }
        public string OptionsJson { get; set; }
        public string ValidationRegex { get; set; }
        public string DefaultValue { get; set; }
    }
}
