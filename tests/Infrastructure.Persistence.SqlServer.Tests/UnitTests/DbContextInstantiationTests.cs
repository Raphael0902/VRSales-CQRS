using FluentAssertions;
using Infrastructure.Persistence.SqlServer.Tests.UnitTests.Fixtures;
using StorIA.Infrastructure.Persistence.SqlServer;
using Xunit;

namespace Infrastructure.Persistence.SqlServer.Tests.UnitTests
{
    public class DbContextInstantiationTests : IClassFixture<DbContextTestFixture>
    {
        private readonly DbContextTestFixture _fixture;

        public DbContextInstantiationTests(DbContextTestFixture fixture)
        {
            _fixture = fixture;
        }

        [Fact]
        public void DesignTimeFactory_Should_CreateDbContextInstance_Successfully()
        {
            // Arrange
            var factory = new SqlServerDbContextFactory();

            // Act
            var dbContext = factory.CreateDbContext(new string[0]);

            // Assert
            dbContext.Should().NotBeNull();
            dbContext.Should().BeOfType<SqlServerDbContext>();
        }

        [Fact]
        public void Constructor_Should_InstantiateWithMockedDependencies_Successfully()
        {
            // Arrange & Act
            var dbContext = _fixture.DbContext;

            // Assert
            dbContext.Should().NotBeNull();
            _fixture.MockUserResolverService.Should().NotBeNull();
            _fixture.MockEncryptableEntityInterceptor.Should().NotBeNull();
        }
    }
}
