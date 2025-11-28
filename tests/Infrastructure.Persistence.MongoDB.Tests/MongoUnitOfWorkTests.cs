using Xunit;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Moq;
using MongoDB.Driver;
using StorIA.Infrastructure.Persistence.MongoDB;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace StorIA.Infrastructure.Persistence.MongoDB.Tests
{
    public class MongoUnitOfWorkTests
    {
        private readonly Mock<MongoContext> _mockContext;
        private readonly Mock<IMongoClient> _mockClient;
        private readonly Mock<IClientSessionHandle> _mockSession;

        public MongoUnitOfWorkTests()
        {
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    { "ConnectionStrings:DefaultConnection", "mongodb://localhost/TestDatabase" }
                })
                .Build();

            _mockContext = new Mock<MongoContext>(configuration);
            _mockClient = new Mock<IMongoClient>();
            _mockSession = new Mock<IClientSessionHandle>();

            _mockContext.Setup(c => c.Client).Returns(_mockClient.Object);
            _mockClient.Setup(c => c.StartSessionAsync(null, default))
                       .ReturnsAsync(_mockSession.Object);
        }

        [Fact]
        public async Task BeginTransactionAsync_Should_Start_Session_And_Transaction()
        {
            // Arrange
            var uow = new MongoUnitOfWork(_mockContext.Object);

            // Act
            await uow.BeginTransactionAsync();

            // Assert
            _mockSession.Verify(s => s.StartTransaction(null), Times.Once);
            uow.CurrentSession.Should().NotBeNull();
        }

        [Fact]
        public async Task CommitTransactionAsync_WhenSessionActive_ShouldCommit()
        {
            // Arrange
            _mockSession.Setup(s => s.IsInTransaction).Returns(true);
            var uow = new MongoUnitOfWork(_mockContext.Object);
            await uow.BeginTransactionAsync();

            // Act
            await uow.CommitTransactionAsync();

            // Assert
            _mockSession.Verify(s => s.CommitTransactionAsync(default), Times.Once);
        }

        [Fact]
        public async Task RollbackTransactionAsync_WhenSessionActive_ShouldAbort()
        {
            // Arrange
            _mockSession.Setup(s => s.IsInTransaction).Returns(true);
            var uow = new MongoUnitOfWork(_mockContext.Object);
            await uow.BeginTransactionAsync();

            // Act
            await uow.RollbackTransactionAsync();

            // Assert
            _mockSession.Verify(s => s.AbortTransactionAsync(default), Times.Once);
        }

        [Fact]
        public async Task CompleteAsync_Should_Commit_On_Success()
        {
            // Arrange
            _mockSession.Setup(s => s.IsInTransaction).Returns(true);
            var uow = new MongoUnitOfWork(_mockContext.Object);
            await uow.BeginTransactionAsync();

            // Act
            var result = await uow.CompleteAsync();

            // Assert
            result.Should().Be(0);
            _mockSession.Verify(s => s.CommitTransactionAsync(default), Times.Once);
            _mockSession.Verify(s => s.AbortTransactionAsync(default), Times.Never);
        }

        [Fact]
        public async Task CompleteAsync_Should_Rollback_On_Failure()
        {
            // Arrange
            _mockSession.Setup(s => s.IsInTransaction).Returns(true);
            _mockSession.Setup(s => s.CommitTransactionAsync(default)).ThrowsAsync(new Exception("Commit failed"));
            var uow = new MongoUnitOfWork(_mockContext.Object);
            await uow.BeginTransactionAsync();

            // Act
            Func<Task> act = async () => await uow.CompleteAsync();

            // Assert
            await act.Should().ThrowAsync<Exception>();
            _mockSession.Verify(s => s.AbortTransactionAsync(default), Times.Once);
        }

        [Fact]
        public void Repository_Properties_Should_Throw_NotImplementedException()
        {
            // Arrange
            var uow = new MongoUnitOfWork(_mockContext.Object);

            // Act & Assert
            Assert.Throws<NotImplementedException>(() => uow.Items);
            Assert.Throws<NotImplementedException>(() => uow.Users);
            Assert.Throws<NotImplementedException>(() => uow.RefreshTokens);
            Assert.Throws<NotImplementedException>(() => uow.Workflows);
            Assert.Throws<NotImplementedException>(() => uow.FieldDefinitions);
            Assert.Throws<NotImplementedException>(() => uow.Roles);
            Assert.Throws<NotImplementedException>(() => uow.Permissions);
            Assert.Throws<NotImplementedException>(() => uow.EntitySchemas);
            Assert.Throws<NotImplementedException>(() => uow.FieldValues);
            Assert.Throws<NotImplementedException>(() => uow.Policies);
            Assert.Throws<NotImplementedException>(() => uow.Tenants);
            Assert.Throws<NotImplementedException>(() => uow.AttributeMappings);
        }
    }
}
