using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using StorIA.Core.Application.Interfaces.Events;
using StorIA.Core.Domain.Entities;
using StorIA.Core.Domain.Events;
using Xunit;

namespace StorIA.Infrastructure.Persistence.EntityFrameworkCore.Tests
{
    public class UnitOfWorkTests : IClassFixture<DatabaseFixture>
    {
        private readonly DatabaseFixture _fixture;
        private readonly Mock<IDomainEventDispatcher> _dispatcherMock;

        public UnitOfWorkTests(DatabaseFixture fixture)
        {
            _fixture = fixture;
            _dispatcherMock = new Mock<IDomainEventDispatcher>();
        }

        [Fact]
        public async Task CommitAsync_ForNewEntity_ShouldSaveChangesAndDispatchCreationEvent()
        {
            // Arrange
            await using var context = _fixture.CreateContext();
            var unitOfWork = new UnitOfWork(context, _dispatcherMock.Object);
            var item = new Item(Guid.NewGuid(), _fixture.TenantId, "Test Item", "SKU123", 10);
            context.Items.Add(item);

            item.DomainEvents.Should().HaveCount(1);
            item.DomainEvents.First().Should().BeOfType<ItemCreatedEvent>();

            // Act
            var result = await unitOfWork.CommitAsync();

            // Assert
            result.Should().Be(1);
            _dispatcherMock.Verify(d => d.Dispatch(It.IsAny<ItemCreatedEvent>()), Times.Once);

            var savedItem = await context.Items.FindAsync(item.Id);
            savedItem.Should().NotBeNull();
            savedItem?.DomainEvents.Should().BeEmpty();
        }

        [Fact]
        public async Task CommitAsync_WhenSaveChangesFails_ShouldNotDispatchEvents()
        {
            // Arrange
            // Create a spy of the real context from the fixture's options
            var contextSpy = new Mock<TestDbContext>(_fixture.Options, _fixture.UserResolverServiceMock.Object, _fixture.Interceptor) { CallBase = true };

            var item = new Item(Guid.NewGuid(), _fixture.TenantId, "Failing Item", "SKU-FAIL", 5);
            contextSpy.Object.Items.Add(item);

            contextSpy.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
                      .ThrowsAsync(new DbUpdateException("Simulated database error"));

            var uow = new UnitOfWork(contextSpy.Object, _dispatcherMock.Object);

            // Act
            Func<Task> act = () => uow.CommitAsync();

            // Assert
            await act.Should().ThrowAsync<DbUpdateException>();
            _dispatcherMock.Verify(d => d.Dispatch(It.IsAny<IDomainEvent>()), Times.Never());
        }

        [Fact]
        public void RepositoryProperties_ShouldReturnNonNullInstances()
        {
            // Arrange
            using var context = _fixture.CreateContext();
            var unitOfWork = new UnitOfWork(context, _dispatcherMock.Object);

            // Act & Assert
            unitOfWork.Items.Should().NotBeNull();
            unitOfWork.Users.Should().NotBeNull();
        }
    }
}
