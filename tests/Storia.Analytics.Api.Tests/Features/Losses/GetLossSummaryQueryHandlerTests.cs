using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using StorIA.Analytics.Api.Application.Abstractions;
using StorIA.Storia.Analytics.Api.Features.Losses;
using StorIA.Storia.Analytics.Api.Models;
using Xunit;

namespace StorIA.Analytics.Api.Tests.Features.Losses
{
    public class GetLossSummaryQueryHandlerTests
    {
        private readonly Mock<IAnalyticsRepository> _analyticsRepositoryMock;
        private readonly GetLossSummaryQueryHandler _handler;

        public GetLossSummaryQueryHandlerTests()
        {
            _analyticsRepositoryMock = new Mock<IAnalyticsRepository>();
            _handler = new GetLossSummaryQueryHandler(_analyticsRepositoryMock.Object);
        }

        [Fact]
        public async Task Handle_Should_ReturnCorrectLossSummary()
        {
            // Arrange
            var query = new GetLossSummaryQuery(DateTime.UtcNow.AddDays(-30), DateTime.UtcNow);
            var expectedSummary = new List<LossSummaryDto>
            {
                new LossSummaryDto { TotalAmount = 1000.0m, TotalLosses = 10 }
            };
            _analyticsRepositoryMock.Setup(x => x.GetLossSummaryAsync(query, default))
                .ReturnsAsync(expectedSummary);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().BeEquivalentTo(expectedSummary);
        }
    }
}
