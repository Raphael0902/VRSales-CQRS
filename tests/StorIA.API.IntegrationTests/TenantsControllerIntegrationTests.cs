
using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Moq;
using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Features.Tenants.Commands;
using StorIA.Core.Application.Features.Tenants.Queries;
using Xunit;

namespace StorIA.API.IntegrationTests
{
    public class TenantsControllerIntegrationTests : BaseIntegrationTests
    {
        public TenantsControllerIntegrationTests(IntegrationTestWebAppFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task CreateTenant_WithValidRequest_ReturnsCreated()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            var newId = Guid.NewGuid();
            mediatorMock.Setup(m => m.Send(It.IsAny<CreateTenantCommand>(), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(newId);

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            var request = new { Name = "Test Tenant" };

            // Act
            var response = await PostAsync("/api/v1/Tenants", request);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        [Fact]
        public async Task GetTenantById_WithExistingId_ReturnsOk()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            var tenantId = Guid.NewGuid();
            mediatorMock.Setup(m => m.Send(It.Is<GetTenantByIdQuery>(q => q.Id == tenantId), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(new TenantDto());

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            // Act
            var response = await GetAsync($"/api/v1/Tenants/{tenantId}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task AssignHomeRegion_WithValidRequest_ReturnsNoContent()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            mediatorMock.Setup(m => m.Send(It.IsAny<AssignTenantHomeRegionCommand>(), It.IsAny<CancellationToken>()))
                        .Returns(Task.FromResult(Unit.Value));

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            var request = new { HomeRegion = "us-east-1" };

            // Act
            var response = await PutAsync($"/api/v1/Tenants/{Guid.NewGuid()}/home-region", request);

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }
    }
}

namespace StorIA.Core.Application.Features.Tenants.Commands
{
    public class CreateTenantCommand : IRequest<Guid> {
        public CreateTenantCommand(string name){}
    }
    public class AssignTenantHomeRegionCommand : IRequest {
        public Guid TenantId { get; set; }
        public string HomeRegion { get; set; }
    }
}

namespace StorIA.Core.Application.Features.Tenants.Queries
{
    public class GetAllTenantsQuery : IRequest<System.Collections.Generic.IEnumerable<TenantDto>> { }
    public class GetTenantByIdQuery : IRequest<TenantDto> { public Guid Id { get; set; } }
}

namespace StorIA.Core.Application.DTOs
{
    public class TenantDto { }
}
