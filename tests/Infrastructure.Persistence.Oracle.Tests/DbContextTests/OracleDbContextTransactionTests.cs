using Bogus;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StorIA.Core.Domain.Entities;
using StorIA.Infrastructure.Persistence.Oracle;
using StorIA.Infrastructure.Persistence.Oracle.Tests.Fixtures;
using Xunit;

public class OracleDbContextTransactionTests : IClassFixture<OracleTestContainerFixture>
{
    private readonly OracleTestContainerFixture _fixture;
    private readonly DbContextOptions<OracleDbContext> _options;

    public OracleDbContextTransactionTests(OracleTestContainerFixture fixture)
    {
        _fixture = fixture;
        var connectionString = $"Data Source={_fixture.Container.Hostname}:{_fixture.Container.GetMappedPublicPort(1521)}/FREEPDB1;User Id=SYSTEM;Password=storia_test;";
        _options = new DbContextOptionsBuilder<OracleDbContext>()
            .UseOracle(connectionString)
            .Options;

        using var context = new OracleDbContext(_options, null!, null!);
        context.Database.Migrate();
    }

    private Faker<Item> GetItemGenerator()
    {
        return new Faker<Item>()
            .CustomInstantiator(f => new Item(
                Guid.NewGuid(),
                Guid.NewGuid(),
                f.Commerce.ProductName(),
                f.Commerce.Ean13(),
                f.Random.Number(1, 100)
            ));
    }

    [Fact]
    public async Task GivenMultipleChanges_WhenExceptionOccurs_ShouldRollbackTransaction()
    {
        // Arrange
        var item1 = GetItemGenerator().Generate();
        var item2 = GetItemGenerator().Generate();
        await using var arrangeContext = new OracleDbContext(_options, null!, null!);
        await arrangeContext.Set<Item>().AddRangeAsync(item1, item2);
        await arrangeContext.SaveChangesAsync();

        await using var actContext = new OracleDbContext(_options, null!, null!);
        var itemToUpdate = await actContext.Set<Item>().FindAsync(item1.Id);
        var itemToDelete = await actContext.Set<Item>().FindAsync(item2.Id);

        itemToUpdate!.UpdateName("This change should be rolled back");
        actContext.Set<Item>().Remove(itemToDelete!);

        // Introduce a conflict or invalid data to force an exception
        var conflictingItem = new Item(item1.Id, Guid.NewGuid(), "Conflicting Item", "CONFLICT-SKU", 1);
        actContext.Set<Item>().Add(conflictingItem);

        // Act & Assert
        await actContext.Invoking(c => c.SaveChangesAsync())
            .Should().ThrowAsync<Exception>(); // Oracle may throw different exceptions

        // Assert that the changes were rolled back
        await using var assertContext = new OracleDbContext(_options, null!, null!);
        var notUpdatedItem = await assertContext.Set<Item>().FindAsync(item1.Id);
        var notDeletedItem = await assertContext.Set<Item>().FindAsync(item2.Id);

        notUpdatedItem!.Name.Should().Be(item1.Name);
        notDeletedItem.Should().NotBeNull();
    }
}
