using System;
using System.Collections.Generic;
using System.Linq.Expressions;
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
    public class GetAllTenantsQueryHandlerTests
    {
        private readonly Mock<IReadModelRepository<TenantReadModel>> _repositoryMock;
        private readonly GetAllTenantsQueryHandler _handler;

        public GetAllTenantsQueryHandlerTests()
        {
            _repositoryMock = new Mock<IReadModelRepository<TenantReadModel>>();
            _handler = new GetAllTenantsQueryHandler(_repositoryMock.Object);
        }

        // Testes
        [Fact]
        public async Task Handle_ShouldReturnAllTenantDtos_WhenTenantsExist()
        {
            // Arrange
            var query = new GetAllTenantsQuery();
            var tenantsFromRepo = new List<TenantReadModel>
            {
                new TenantReadModel { Id = Guid.NewGuid(), Name = "Tenant 1", Identifier = "t1", IsActive = true },
                new TenantReadModel { Id = Guid.NewGuid(), Name = "Tenant 2", Identifier = "t2", IsActive = false }
            };

            _repositoryMock.Setup(r => r.FindAsync(It.IsAny<Expression<Func<TenantReadModel, bool>>>()))
                .ReturnsAsync(tenantsFromRepo);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().HaveCount(2);
            result.Should().BeEquivalentTo(tenantsFromRepo, options => options.ExcludingMissingMembers());
        }

        [Fact]
        public async Task Handle_ShouldReturnEmptyList_WhenNoTenantsExist()
        {
            // Arrange
            var query = new GetAllTenantsQuery();
            var tenantsFromRepo = new List<TenantReadModel>();

            _repositoryMock.Setup(r => r.FindAsync(It.IsAny<Expression<Func<TenantReadModel, bool>>>()))
                .ReturnsAsync(tenantsFromRepo);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEmpty();
        }
    }
}
