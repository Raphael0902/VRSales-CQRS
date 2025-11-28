
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Moq;
using StorIA.Core.Application.Queries;
using Xunit;

namespace StorIA.API.IntegrationTests
{
    public class DashboardControllerIntegrationTests : BaseIntegrationTests
    {
        public DashboardControllerIntegrationTests(IntegrationTestWebAppFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task GetDashboardMetrics_WithValidRequest_ReturnsOk()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            var metrics = new DashboardMetricsDto { TotalCustomers = 10, TotalSales = 100.50m };
            mediatorMock.Setup(m => m.Send(It.IsAny<GetDashboardMetricsQuery>(), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(metrics);

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            // Act
            var response = await GetAsync("/api/v1/dashboard/metrics");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var result = await DeserializeResponse<DashboardMetricsDto>(response);
            Assert.Equal(10, result.TotalCustomers);
            Assert.Equal(100.50m, result.TotalSales);
        }

        [Fact]
        public async Task GetDashboardMetrics_WithoutAuthorization_ReturnsUnauthorized()
        {
            // Arrange
            var client = _factory.CreateClient();

            // Act
            var response = await GetAsync("/api/v1/dashboard/metrics");

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }
}

namespace StorIA.Core.Application.Queries
{
    public class GetDashboardMetricsQuery : IRequest<DashboardMetricsDto> { }

    public class DashboardMetricsDto
    {
        public int TotalCustomers { get; set; }
        public decimal TotalSales { get; set; }
    }
}
