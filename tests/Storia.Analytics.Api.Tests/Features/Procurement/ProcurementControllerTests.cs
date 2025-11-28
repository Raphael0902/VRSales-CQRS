using System;
using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using StorIA.Analytics.Api.Tests.Common;
using StorIA.Storia.Analytics.Api.Features.Procurement.Queries;
using StorIA.Storia.Analytics.Api.Models;
using Xunit;

namespace StorIA.Analytics.Api.Tests.Features.Procurement
{
    public class ProcurementControllerTests : IClassFixture<TestHost>
    {
        private readonly TestHost _testHost;

        public ProcurementControllerTests(TestHost testHost)
        {
            _testHost = testHost;
            _testHost.AnalyticsRepositoryMock.Reset();
        }

        [Fact]
        public async Task GetPayablesAging_Should_ReturnOk()
        {
            // Arrange
            _testHost.AnalyticsRepositoryMock.Setup(x => x.GetPayablesAgingAsync(It.IsAny<GetPayablesAgingQuery>(), default))
                .ReturnsAsync(new PayablesAgingDto());
            var client = _testHost.CreateClient();

            // Act
            var response = await client.GetAsync("/api/procurement/payables-aging");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var content = await response.Content.ReadFromJsonAsync<PayablesAgingDto>();
            content.Should().NotBeNull();
        }

        [Fact]
        public async Task GetSpendAnalysis_Should_ReturnOk()
        {
            // Arrange
            _testHost.AnalyticsRepositoryMock.Setup(x => x.GetSpendAnalysisAsync(It.IsAny<GetSpendAnalysisQuery>(), default))
                .ReturnsAsync(new SpendAnalysisDto());
            var client = _testHost.CreateClient();

            // Act
            var response = await client.GetAsync($"/api/procurement/spend-analysis?StartDate={DateTime.UtcNow.AddDays(-30):yyyy-MM-dd}&EndDate={DateTime.UtcNow:yyyy-MM-dd}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var content = await response.Content.ReadFromJsonAsync<SpendAnalysisDto>();
            content.Should().NotBeNull();
        }
    }
}
