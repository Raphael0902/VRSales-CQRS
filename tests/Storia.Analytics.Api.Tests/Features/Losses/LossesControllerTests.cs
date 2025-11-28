using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using StorIA.Analytics.Api.Tests.Common;
using StorIA.Storia.Analytics.Api.Features.Losses;
using StorIA.Storia.Analytics.Api.Models;
using Xunit;

namespace StorIA.Analytics.Api.Tests.Features.Losses
{
    public class LossesControllerTests : IClassFixture<TestHost>
    {
        private readonly TestHost _testHost;

        public LossesControllerTests(TestHost testHost)
        {
            _testHost = testHost;
            _testHost.AnalyticsRepositoryMock.Reset();
        }

        [Fact]
        public async Task GetLossSummary_Should_ReturnOk()
        {
            // Arrange
            _testHost.AnalyticsRepositoryMock.Setup(x => x.GetLossSummaryAsync(It.IsAny<GetLossSummaryQuery>(), default))
                .ReturnsAsync(new List<LossSummaryDto>());
            var client = _testHost.CreateClient();

            // Act
            var response = await client.GetAsync($"/api/losses/summary?StartDate={DateTime.UtcNow.AddDays(-30):yyyy-MM-dd}&EndDate={DateTime.UtcNow:yyyy-MM-dd}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var content = await response.Content.ReadFromJsonAsync<IEnumerable<LossSummaryDto>>();
            content.Should().NotBeNull();
        }
    }
}
