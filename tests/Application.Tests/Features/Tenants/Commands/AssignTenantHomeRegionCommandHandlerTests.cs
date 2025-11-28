using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using StorIA.Core.Application.Common.Exceptions;
using StorIA.Core.Application.Features.Tenants.Commands;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities.Aggregates;
using StorIA.Core.Domain.Events.Tenant;
using StorIA.Infrastructure.Handlers.Tenants;
using Xunit;

namespace StorIA.Application.Tests.Features.Tenants.Commands
{
    public class AssignTenantHomeRegionCommandHandlerTests
    {
        private readonly Mock<IAggregateRepository<Tenant>> _tenantRepositoryMock;
        private readonly AssignTenantHomeRegionCommandHandler _handler;

        public AssignTenantHomeRegionCommandHandlerTests()
        {
            _tenantRepositoryMock = new Mock<IAggregateRepository<Tenant>>();
            _handler = new AssignTenantHomeRegionCommandHandler(_tenantRepositoryMock.Object);
        }

        private Tenant ReconstituteTenant(Guid id, string name, string initialRegion)
        {
            var tenant = new Tenant();
            var stream = new[]
            {
                new TenantCreatedEvent(id, name, initialRegion)
            };
            tenant.LoadFromHistory(stream);
            return tenant;
        }

        [Fact]
        public async Task Handle_Should_AssignHomeRegion_WhenTenantExists()
        {
            // Arrange
            var tenantId = Guid.NewGuid();
            var command = new AssignTenantHomeRegionCommand
            {
                TenantId = tenantId,
                HomeRegion = "us-east-1"
            };
            var tenant = ReconstituteTenant(tenantId, "Test Tenant", "us-west-1");

            _tenantRepositoryMock.Setup(r => r.GetByIdAsync(command.TenantId))
                .ReturnsAsync(tenant);

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert
            _tenantRepositoryMock.Verify(r => r.GetByIdAsync(command.TenantId), Times.Once);
            tenant.HomeRegion.Should().Be(command.HomeRegion);
            _tenantRepositoryMock.Verify(r => r.SaveAsync(tenant), Times.Once);
        }

        [Fact]
        public async Task Handle_Should_ThrowNotFoundException_WhenTenantDoesNotExist()
        {
            // Arrange
            var command = new AssignTenantHomeRegionCommand
            {
                TenantId = Guid.NewGuid(),
                HomeRegion = "us-east-1"
            };

            _tenantRepositoryMock.Setup(r => r.GetByIdAsync(command.TenantId))
                .ReturnsAsync((Tenant)null);

            // Act
            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<NotFoundException>();
            _tenantRepositoryMock.Verify(r => r.SaveAsync(It.IsAny<Tenant>()), Times.Never);
        }

        [Fact]
        public async Task Handle_Should_ThrowNotFoundException_WhenTenantIdIsEmptyGuid()
        {
            // Arrange
            var command = new AssignTenantHomeRegionCommand
            {
                TenantId = Guid.Empty,
                HomeRegion = "us-east-1"
            };
             _tenantRepositoryMock.Setup(r => r.GetByIdAsync(Guid.Empty))
                .ReturnsAsync((Tenant)null);

            // Act
            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<NotFoundException>();
            _tenantRepositoryMock.Verify(r => r.GetByIdAsync(Guid.Empty), Times.Once);
            _tenantRepositoryMock.Verify(r => r.SaveAsync(It.IsAny<Tenant>()), Times.Never);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public async Task Handle_Should_AssignEmptyOrNullHomeRegion_WhenProvided(string homeRegion)
        {
            // Arrange
            var tenantId = Guid.NewGuid();
            var command = new AssignTenantHomeRegionCommand
            {
                TenantId = tenantId,
                HomeRegion = homeRegion
            };
            var tenant = ReconstituteTenant(tenantId, "Test Tenant", "us-west-1");

            _tenantRepositoryMock.Setup(r => r.GetByIdAsync(command.TenantId))
                .ReturnsAsync(tenant);

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert
            tenant.HomeRegion.Should().Be(homeRegion);
            _tenantRepositoryMock.Verify(r => r.SaveAsync(tenant), Times.Once);
        }
    }
}
