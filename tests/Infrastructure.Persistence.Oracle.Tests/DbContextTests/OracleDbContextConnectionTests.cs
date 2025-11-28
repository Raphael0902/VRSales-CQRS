using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StorIA.Infrastructure.Persistence.Oracle;
using StorIA.Infrastructure.Persistence.Oracle.Tests.Fixtures;
using Xunit;

public class OracleDbContextConnectionTests : IClassFixture<OracleTestContainerFixture>
{
    private readonly OracleTestContainerFixture _fixture;

    public OracleDbContextConnectionTests(OracleTestContainerFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task GivenOracleContainerIsRunning_WhenConnecting_ShouldSucceed()
    {
        // Arrange
        var connectionString = $"Data Source={_fixture.Container.Hostname}:{_fixture.Container.GetMappedPublicPort(1521)}/FREEPDB1;User Id=SYSTEM;Password=storia_test;";
        var options = new DbContextOptionsBuilder<OracleDbContext>()
            .UseOracle(connectionString)
            .Options;

        await using var context = new OracleDbContext(options, null!, null!);

        // Act
        var canConnect = await context.Database.CanConnectAsync();

        // Assert
        canConnect.Should().BeTrue();
    }
}
