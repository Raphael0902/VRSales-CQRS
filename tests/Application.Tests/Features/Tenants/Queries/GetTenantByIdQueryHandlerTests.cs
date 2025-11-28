using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using StorIA.Core.Application.Features.Tenants.Queries;
using StorIA.Core.Application.Interfaces.Repositories;
using StorIA.Core.Domain.ReadModels;
using StorIA.Infrastructure.Handlers.Tenants.Queries;
using Xunit;

namespace StorIA.Application.Tests.Features.Tenants.Queries
{
    public class GetTenantByIdQueryHandlerTests
    {
        private readonly Mock<IReadModelRepository<TenantReadModel>> _readModelRepositoryMock;
        private readonly GetTenantByIdQueryHandler _handler;

        public GetTenantByIdQueryHandlerTests()
        {
            _readModelRepositoryMock = new Mock<IReadModelRepository<TenantReadModel>>();
            _handler = new GetTenantByIdQueryHandler(_readModelRepositoryMock.Object);
        }

        [Fact]
        public async Task Handle_Should_ReturnTenantDto_WhenTenantExists()
        {
            // Arrange
            var query = new GetTenantByIdQuery { Id = Guid.NewGuid() };
            var tenantReadModel = new TenantReadModel
            {
                Id = query.Id,
                Name = "Test Tenant",
                Identifier = "test-tenant",
                IsActive = true
            };

            _readModelRepositoryMock.Setup(r => r.GetByIdAsync(query.Id))
                .ReturnsAsync(tenantReadModel);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(tenantReadModel.Id);
            result.Name.Should().Be(tenantReadModel.Name);
            result.Identifier.Should().Be(tenantReadModel.Identifier);
            result.IsActive.Should().Be(tenantReadModel.IsActive);
        }

        [Fact]
        public async Task Handle_Should_ReturnNull_WhenTenantDoesNotExist()
        {
            // Arrange
            var query = new GetTenantByIdQuery { Id = Guid.NewGuid() };

            _readModelRepositoryMock.Setup(r => r.GetByIdAsync(query.Id))
                .ReturnsAsync((TenantReadModel)null);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task Handle_Should_ReturnNull_WhenTenantIdIsEmptyGuid()
        {
            // Arrange
            var query = new GetTenantByIdQuery { Id = Guid.Empty };

             _readModelRepositoryMock.Setup(r => r.GetByIdAsync(Guid.Empty))
                .ReturnsAsync((TenantReadModel)null);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().BeNull();
            _readModelRepositoryMock.Verify(r => r.GetByIdAsync(Guid.Empty), Times.Once);
        }
    }
}
