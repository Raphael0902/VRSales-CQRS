
using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Moq;
using StorIA.Core.Application.Queries;
using Xunit;

namespace StorIA.API.IntegrationTests
{
    public class ReportsControllerIntegrationTests : BaseIntegrationTests
    {
        public ReportsControllerIntegrationTests(IntegrationTestWebAppFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task GetSalesAnalytics_WithValidDateRange_ReturnsOk()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            mediatorMock.Setup(m => m.Send(It.IsAny<GetSalesAnalyticsQuery>(), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(new SalesAnalyticsDto());

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            var startDate = DateTime.UtcNow.AddDays(-30).ToString("o");
            var endDate = DateTime.UtcNow.ToString("o");

            // Act
            var response = await GetAsync($"/api/v1/reports/sales-analytics?startDate={startDate}&endDate={endDate}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetSalesAnalytics_WithInvalidDateRange_ReturnsBadRequest()
        {
            // Arrange
            var startDate = DateTime.UtcNow.ToString("o");
            var endDate = DateTime.UtcNow.AddDays(-30).ToString("o");

            // Act
            var response = await GetAsync($"/api/v1/reports/sales-analytics?startDate={startDate}&endDate={endDate}");

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
    }
}

namespace StorIA.Core.Application.Queries
{
    public class GetSalesAnalyticsQuery : IRequest<SalesAnalyticsDto> {
        public GetSalesAnalyticsQuery(DateTime start, DateTime end){}
    }
    public class SalesAnalyticsDto { }
}
