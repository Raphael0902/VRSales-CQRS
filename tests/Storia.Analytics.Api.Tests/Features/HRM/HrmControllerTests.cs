using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using StorIA.Analytics.Api.Features.HRM.Queries;
using StorIA.Analytics.Api.Models.HRM;
using StorIA.Analytics.Api.Tests.Common;
using Xunit;

namespace StorIA.Analytics.Api.Tests.Features.HRM
{
    public class HrmControllerTests : IClassFixture<TestHost>
    {
        private readonly TestHost _testHost;

        public HrmControllerTests(TestHost testHost)
        {
            _testHost = testHost;
            _testHost.AnalyticsRepositoryMock.Reset();
        }

        [Fact]
        public async Task GetHeadcount_WithoutParameters_Should_ReturnOk()
        {
            // Arrange
            _testHost.AnalyticsRepositoryMock.Setup(x => x.GetHeadcountAsync(It.IsAny<GetHeadcountQuery>(), default))
                .ReturnsAsync(new List<HeadcountDto>());
            var client = _testHost.CreateClient();

            // Act
            var response = await client.GetAsync("/api/hrm/headcount");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var content = await response.Content.ReadFromJsonAsync<IEnumerable<HeadcountDto>>();
            content.Should().NotBeNull();
        }

        [Fact]
        public async Task GetHeadcount_WithParameters_Should_ReturnOk()
        {
            // Arrange
            _testHost.AnalyticsRepositoryMock.Setup(x => x.GetHeadcountAsync(It.IsAny<GetHeadcountQuery>(), default))
                .ReturnsAsync(new List<HeadcountDto>());
            var client = _testHost.CreateClient();

            // Act
            var response = await client.GetAsync("/api/hrm/headcount?AsOfDate=2025-01-01&Department=Engineering&Location=Remote");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var content = await response.Content.ReadFromJsonAsync<IEnumerable<HeadcountDto>>();
            content.Should().NotBeNull();
        }

        [Fact]
        public async Task GetLaborCost_WithoutParameters_Should_ReturnOk()
        {
            // Arrange
            _testHost.AnalyticsRepositoryMock.Setup(x => x.GetLaborCostAsync(It.IsAny<GetLaborCostQuery>(), default))
                .ReturnsAsync(new List<LaborCostDto>());
            var client = _testHost.CreateClient();

            // Act
            var response = await client.GetAsync("/api/hrm/labor-cost");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var content = await response.Content.ReadFromJsonAsync<IEnumerable<LaborCostDto>>();
            content.Should().NotBeNull();
        }

        [Fact]
        public async Task GetLaborCost_WithParameters_Should_ReturnOk()
        {
            // Arrange
            _testHost.AnalyticsRepositoryMock.Setup(x => x.GetLaborCostAsync(It.IsAny<GetLaborCostQuery>(), default))
                .ReturnsAsync(new List<LaborCostDto>());
            var client = _testHost.CreateClient();

            // Act
            var response = await client.GetAsync("/api/hrm/labor-cost?Period=2025-01&CostCenter=Engineering");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var content = await response.Content.ReadFromJsonAsync<IEnumerable<LaborCostDto>>();
            content.Should().NotBeNull();
        }
    }
}
