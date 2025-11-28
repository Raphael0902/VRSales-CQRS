using Dapper;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace StorIA.Infrastructure.Persistence.MySql.Tests;

public class ConnectivityTests : MySqlTestBase
{
    [Fact]
    public async Task CanConnect_And_DatabaseIsCreated()
    {
        // Arrange
        using var scope = ServiceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<MySqlDbContext>();
        var connection = context.Database.GetDbConnection();

        // Act
        var result = await connection.ExecuteScalarAsync<int>("SELECT 1");

        // Assert
        result.Should().Be(1);
    }

    [Fact]
    public async Task TestEntities_Tables_AreCreated()
    {
        // Arrange
        using var scope = ServiceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<MySqlDbContext>();
        var connection = context.Database.GetDbConnection();

        // Act
        var tables = await connection.QueryAsync<string>("SHOW TABLES;");

        // Assert
        tables.Should().Contain("TestEntities");
        tables.Should().Contain("EncryptableTestEntities");
    }
}
