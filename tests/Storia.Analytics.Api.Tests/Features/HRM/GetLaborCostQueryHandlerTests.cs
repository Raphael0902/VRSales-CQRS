using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using StorIA.Analytics.Api.Application.Abstractions;
using StorIA.Analytics.Api.Features.HRM.Handlers;
using StorIA.Analytics.Api.Features.HRM.Queries;
using StorIA.Analytics.Api.Models.HRM;
using Xunit;

namespace StorIA.Analytics.Api.Tests.Features.HRM
{
    public class GetLaborCostQueryHandlerTests
    {
        private readonly Mock<IAnalyticsRepository> _analyticsRepositoryMock;
        private readonly GetLaborCostQueryHandler _handler;

        public GetLaborCostQueryHandlerTests()
        {
            _analyticsRepositoryMock = new Mock<IAnalyticsRepository>();
            _handler = new GetLaborCostQueryHandler(_analyticsRepositoryMock.Object);
        }

        [Fact]
        public async Task Handle_Should_ReturnLaborCostData()
        {
            // Arrange
            var query = new GetLaborCostQuery();
            var expectedLaborCost = new List<LaborCostDto>
            {
                new LaborCostDto { CostCenter = "Engineering", Period = "2025-01", TotalGrossPay = 100000, TotalNetPay = 70000, TotalTaxes = 20000, TotalBenefits = 10000 }
            };
            _analyticsRepositoryMock.Setup(x => x.GetLaborCostAsync(query, default)).ReturnsAsync(expectedLaborCost);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().BeEquivalentTo(expectedLaborCost);
        }
    }
}
