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
    public class GetPayablesAgingQueryHandlerTests
    {
        private readonly Mock<IAnalyticsRepository> _analyticsRepositoryMock;
        private readonly GetPayablesAgingQueryHandler _handler;

        public GetPayablesAgingQueryHandlerTests()
        {
            _analyticsRepositoryMock = new Mock<IAnalyticsRepository>();
            _handler = new GetPayablesAgingQueryHandler(_analyticsRepositoryMock.Object);
        }

        [Fact]
        public async Task Handle_Should_ReturnPayablesAgingData()
        {
            // Arrange
            var query = new GetPayablesAgingQuery();
            var expectedData = new PayablesAgingDto();
            _analyticsRepositoryMock.Setup(x => x.GetPayablesAgingAsync(query, default)).ReturnsAsync(expectedData);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().BeEquivalentTo(expectedData);
        }
    }
}
