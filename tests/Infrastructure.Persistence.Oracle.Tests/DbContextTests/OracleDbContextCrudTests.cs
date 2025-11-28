using Bogus;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StorIA.Core.Domain.Entities;
using StorIA.Infrastructure.Persistence.Oracle;
using StorIA.Infrastructure.Persistence.Oracle.Tests.Fixtures;
using Xunit;

public class OracleDbContextCrudTests : IClassFixture<OracleTestContainerFixture>
{
    private readonly OracleTestContainerFixture _fixture;
    private readonly DbContextOptions<OracleDbContext> _options;

    public OracleDbContextCrudTests(OracleTestContainerFixture fixture)
    {
        _fixture = fixture;
        var connectionString = $"Data Source={_fixture.Container.Hostname}:{_fixture.Container.GetMappedPublicPort(1521)}/FREEPDB1;User Id=SYSTEM;Password=storia_test;";
        _options = new DbContextOptionsBuilder<OracleDbContext>()
            .UseOracle(connectionString)
            .Options;

        // Ensure the database is created and migrations are applied.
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
    public async Task GivenNewItem_WhenAddedToContext_ShouldBeSavedToDatabase()
    {
        // Arrange
        var item = GetItemGenerator().Generate();
        await using var context = new OracleDbContext(_options, null!, null!);

        // Act
        await context.Set<Item>().AddAsync(item);
        await context.SaveChangesAsync();

        // Assert
        var savedItem = await context.Set<Item>().FindAsync(item.Id);
        savedItem.Should().NotBeNull();
        savedItem.Should().BeEquivalentTo(item);
    }

    [Fact]
    public async Task GivenExistingItem_WhenUpdated_ShouldReflectChangesInDatabase()
    {
        // Arrange
        var item = GetItemGenerator().Generate();
        await using var arrangeContext = new OracleDbContext(_options, null!, null!);
        await arrangeContext.Set<Item>().AddAsync(item);
        await arrangeContext.SaveChangesAsync();

        var newName = "Updated Test Item Name";
        await using var actContext = new OracleDbContext(_options, null!, null!);
        var itemToUpdate = await actContext.Set<Item>().FindAsync(item.Id);

        // Act
        itemToUpdate!.UpdateName(newName);
        await actContext.SaveChangesAsync();

        // Assert
        await using var assertContext = new OracleDbContext(_options, null!, null!);
        var updatedItem = await assertContext.Set<Item>().FindAsync(item.Id);
        updatedItem!.Name.Should().Be(newName);
    }

    [Fact]
    public async Task GivenExistingItem_WhenDeleted_ShouldBeRemovedFromDatabase()
    {
        // Arrange
        var item = GetItemGenerator().Generate();
        await using var arrangeContext = new OracleDbContext(_options, null!, null!);
        await arrangeContext.Set<Item>().AddAsync(item);
        await arrangeContext.SaveChangesAsync();

        await using var actContext = new OracleDbContext(_options, null!, null!);
        var itemToDelete = await actContext.Set<Item>().FindAsync(item.Id);

        // Act
        actContext.Set<Item>().Remove(itemToDelete!);
        await actContext.SaveChangesAsync();

        // Assert
        await using var assertContext = new OracleDbContext(_options, null!, null!);
        var deletedItem = await assertContext.Set<Item>().FindAsync(item.Id);
        deletedItem.Should().BeNull();
    }
}
