using System;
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
    public class GetHeadcountQueryHandlerTests
    {
        private readonly Mock<IAnalyticsRepository> _analyticsRepositoryMock;
        private readonly GetHeadcountQueryHandler _handler;

        public GetHeadcountQueryHandlerTests()
        {
            _analyticsRepositoryMock = new Mock<IAnalyticsRepository>();
            _handler = new GetHeadcountQueryHandler(_analyticsRepositoryMock.Object);
        }

        [Fact]
        public async Task Handle_Should_ReturnHeadcountData()
        {
            // Arrange
            var query = new GetHeadcountQuery();
            var expectedHeadcount = new List<HeadcountDto>
            {
                new HeadcountDto { Department = "Engineering", Location = "Remote", Count = 10, AsOfDate = DateTime.UtcNow }
            };
            _analyticsRepositoryMock.Setup(x => x.GetHeadcountAsync(query, default)).ReturnsAsync(expectedHeadcount);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().BeEquivalentTo(expectedHeadcount);
        }
    }
}
