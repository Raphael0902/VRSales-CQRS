using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using StorIA.Analytics.Api.Application.Abstractions;
using StorIA.Storia.Analytics.Api.Features.Procurement.Handlers;
using StorIA.Storia.Analytics.Api.Features.Procurement.Queries;
using StorIA.Storia.Analytics.Api.Models;
using Xunit;

namespace StorIA.Analytics.Api.Tests.Features.Procurement
{
    public class GetSpendAnalysisQueryHandlerTests
    {
        private readonly Mock<IAnalyticsRepository> _analyticsRepositoryMock;
        private readonly GetSpendAnalysisQueryHandler _handler;

        public GetSpendAnalysisQueryHandlerTests()
        {
            _analyticsRepositoryMock = new Mock<IAnalyticsRepository>();
            _handler = new GetSpendAnalysisQueryHandler(_analyticsRepositoryMock.Object);
        }

        [Fact]
        public async Task Handle_Should_ReturnSpendAnalysisData()
        {
            // Arrange
            var query = new GetSpendAnalysisQuery { StartDate = DateTime.UtcNow.AddDays(-30), EndDate = DateTime.UtcNow };
            var expectedData = new SpendAnalysisDto();
            _analyticsRepositoryMock.Setup(x => x.GetSpendAnalysisAsync(query, default)).ReturnsAsync(expectedData);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().BeEquivalentTo(expectedData);
        }
    }
}
