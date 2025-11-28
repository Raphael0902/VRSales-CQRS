
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Moq;
using StorIA.Core.Application.Features.Audit.Queries;
using Xunit;

namespace StorIA.API.IntegrationTests
{
    public class AuditControllerIntegrationTests : BaseIntegrationTests
    {
        public AuditControllerIntegrationTests(IntegrationTestWebAppFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task GetAuditLogs_WithValidQuery_ReturnsOk()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            var auditLogs = new List<AuditLogDto>
            {
                new AuditLogDto { Id = Guid.NewGuid(), EventType = "UserCreated" }
            };
            mediatorMock.Setup(m => m.Send(It.IsAny<GetAuditLogsQuery>(), default(CancellationToken)))
                        .ReturnsAsync(auditLogs);

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    services.AddSingleton(mediatorMock.Object);
                });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            // Act
            var response = await GetAsync("/api/v1/audit?page=1&pageSize=10");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var result = await DeserializeResponse<List<AuditLogDto>>(response);
            Assert.Single(result);
        }

        [Fact]
        public async Task GetAuditLogs_WithoutAuthorization_ReturnsUnauthorized()
        {
            // Arrange
            var client = _factory.CreateClient();

            // Act
            var response = await GetAsync("/api/v1/audit");

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }
}

namespace StorIA.Core.Application.Features.Audit.Queries
{
    public class GetAuditLogsQuery : IRequest<IEnumerable<AuditLogDto>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string SortOrder { get; set; } = "desc";
        public Guid? UserId { get; set; }
        public string? EventType { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    public class AuditLogDto
    {
        public Guid Id { get; set; }
        public string EventType { get; set; }
    }
}
