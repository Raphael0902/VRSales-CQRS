
using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Moq;
using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Features.Losses.Commands;
using StorIA.Core.Application.Features.Losses.Queries;
using Xunit;

namespace StorIA.API.IntegrationTests
{
    public class LossesControllerIntegrationTests : BaseIntegrationTests
    {
        public LossesControllerIntegrationTests(IntegrationTestWebAppFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task ReportLoss_WithValidCommand_ReturnsCreated()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            var newId = Guid.NewGuid();
            mediatorMock.Setup(m => m.Send(It.IsAny<ReportLossCommand>(), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(newId);

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            var command = new { TenantId = Guid.NewGuid(), Description = "Test Loss", Amount = 100.0m, DateOfLoss = DateTime.UtcNow, ReportedBy = Guid.NewGuid() };

            // Act
            var response = await PostAsync("/api/v1/losses", command);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        [Fact]
        public async Task GetLossById_WithExistingId_ReturnsOk()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            var lossId = Guid.NewGuid();
            mediatorMock.Setup(m => m.Send(It.Is<GetLossByIdQuery>(q => q.Id == lossId), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(new LossDto());

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            // Act
            var response = await GetAsync($"/api/v1/losses/{lossId}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task ValidateLoss_WithValidCommand_ReturnsNoContent()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            mediatorMock.Setup(m => m.Send(It.IsAny<ValidateLossCommand>(), It.IsAny<CancellationToken>()))
                        .Returns(Task.FromResult(Unit.Value));

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            var command = new { ValidatorId = Guid.NewGuid(), Justification = "Valid" };

            // Act
            var response = await PostAsync($"/api/v1/losses/{Guid.NewGuid()}/validate", command);

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }
    }
}

namespace StorIA.Core.Application.Features.Losses.Commands
{
    public class ReportLossCommand : IRequest<Guid> {
        public ReportLossCommand(Guid tenantId, string desc, decimal amount, DateTime date, Guid reportedBy){}
    }
    public class ValidateLossCommand : IRequest {
        public ValidateLossCommand(Guid id, Guid validatorId, string justification){}
    }
}

namespace StorIA.Core.Application.Features.Losses.Queries
{
    public class GetLossByIdQuery : IRequest<LossDto> {
        public GetLossByIdQuery(Guid id){}
        public Guid Id { get; }
    }
    public class GetLossHistoryQuery : IRequest<object> {
        public GetLossHistoryQuery(Guid id){}
    }
    public class GetLossesQuery : IRequest<PagedResult<LossDto>> {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}
namespace StorIA.Core.Application.DTOs
{
    public class LossDto { }
}
