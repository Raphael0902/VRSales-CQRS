using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using StorIA.Core.Application.DTOs.Audit;
using StorIA.Core.Application.Features.Audit.Queries;
using StorIA.Core.Application.Interfaces;
using StorIA.Infrastructure.Handlers.Audit;
using Xunit;

namespace StorIA.Application.Tests.Features.Audit.Queries
{
    public class GetAuditLogsQueryHandlerTests
    {
        private readonly Mock<IAuditQueryRepository> _auditQueryRepositoryMock;
        private readonly GetAuditLogsQueryHandler _handler;

        public GetAuditLogsQueryHandlerTests()
        {
            _auditQueryRepositoryMock = new Mock<IAuditQueryRepository>();
            _handler = new GetAuditLogsQueryHandler(_auditQueryRepositoryMock.Object);
        }

        [Fact]
        public async Task Handle_Should_PassQueryToRepositoryAndReturnResults()
        {
            // Arrange
            var query = new GetAuditLogsQuery
            {
                StartDate = DateTime.UtcNow.AddDays(-1),
                EventType = "UserLogin",
                Page = 1,
                PageSize = 50
            };

            var expectedLogs = new List<AuditLogDto>
            {
                new AuditLogDto { Id = "1", EventName = "UserLogin", Timestamp = DateTime.UtcNow },
                new AuditLogDto { Id = "2", EventName = "UserLogin", Timestamp = DateTime.UtcNow.AddMinutes(-10) }
            };

            _auditQueryRepositoryMock.Setup(r => r.GetLogsAsync(query))
                .ReturnsAsync(expectedLogs);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().BeEquivalentTo(expectedLogs);
            _auditQueryRepositoryMock.Verify(r => r.GetLogsAsync(query), Times.Once);
        }

        [Fact]
        public async Task Handle_Should_ReturnEmptyList_WhenRepositoryFindsNoLogs()
        {
            // Arrange
            var query = new GetAuditLogsQuery { EventType = "NonExistentEvent" };
            var emptyLogs = new List<AuditLogDto>();

            _auditQueryRepositoryMock.Setup(r => r.GetLogsAsync(query))
                .ReturnsAsync(emptyLogs);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEmpty();
            _auditQueryRepositoryMock.Verify(r => r.GetLogsAsync(query), Times.Once);
        }
    }
}
