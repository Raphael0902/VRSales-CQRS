using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StorIA.Core.Domain.Entities;
using Xunit;

namespace StorIA.Infrastructure.Persistence.EntityFrameworkCore.Tests
{
    public class RepositoryTests : IClassFixture<DatabaseFixture>
    {
        private readonly DatabaseFixture _fixture;

        public RepositoryTests(DatabaseFixture fixture)
        {
            _fixture = fixture;
            // Clean the database before each test to ensure isolation
            using var context = _fixture.CreateContext();
            context.Items.RemoveRange(context.Items);
            context.SaveChanges();
        }

        private async Task SeedDatabaseAsync(params Item[] items)
        {
            await using var context = _fixture.CreateContext();
            context.Items.AddRange(items);
            await context.SaveChangesAsync();
        }

        [Fact]
        public async Task GetByIdAsync_WhenItemExists_ShouldReturnItem()
        {
            // Arrange
            await using var context = _fixture.CreateContext();
            var repository = new Repository<Item>(context);
            var item = new Item(Guid.NewGuid(), _fixture.TenantId, "Test Item", "SKU123", 10);
            await SeedDatabaseAsync(item);

            // Act
            var result = await repository.GetByIdAsync(item.Id);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(item, options => options.Excluding(o => o.DomainEvents));
        }

        [Fact]
        public async Task GetByIdAsync_WhenItemDoesNotExist_ShouldReturnNull()
        {
            // Arrange
            await using var context = _fixture.CreateContext();
            var repository = new Repository<Item>(context);
            var nonExistentId = Guid.NewGuid();

            // Act
            var result = await repository.GetByIdAsync(nonExistentId);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task GetAllAsync_WhenItemsExist_ShouldReturnAllItems()
        {
            // Arrange
            await using var context = _fixture.CreateContext();
            var repository = new Repository<Item>(context);
            var item1 = new Item(Guid.NewGuid(), _fixture.TenantId, "Item 1", "SKU1", 5);
            var item2 = new Item(Guid.NewGuid(), _fixture.TenantId, "Item 2", "SKU2", 15);
            await SeedDatabaseAsync(item1, item2);

            // Act
            var result = await repository.GetAllAsync();

            // Assert
            result.Should().HaveCount(2);
            result.Should().ContainEquivalentOf(item1, options => options.Excluding(o => o.DomainEvents));
            result.Should().ContainEquivalentOf(item2, options => options.Excluding(o => o.DomainEvents));
        }

        [Fact]
        public async Task GetAllAsync_WhenNoItemsExist_ShouldReturnEmptyList()
        {
            // Arrange
            await using var context = _fixture.CreateContext();
            var repository = new Repository<Item>(context);

            // Act
            var result = await repository.GetAllAsync();

            // Assert
            result.Should().BeEmpty();
        }

        [Fact]
        public async Task Find_WhenPredicateMatches_ShouldReturnMatchingItems()
        {
            // Arrange
            await using var context = _fixture.CreateContext();
            var repository = new Repository<Item>(context);
            var item1 = new Item(Guid.NewGuid(), _fixture.TenantId, "Searchable Item", "SKU-S1", 1);
            var item2 = new Item(Guid.NewGuid(), _fixture.TenantId, "Another Item", "SKU-A1", 2);
            var item3 = new Item(Guid.NewGuid(), _fixture.TenantId, "Searchable Too", "SKU-S2", 3);
            await SeedDatabaseAsync(item1, item2, item3);

            // Act
            var result = await repository.Find(i => i.Name.StartsWith("Searchable")).ToListAsync();

            // Assert
            result.Should().HaveCount(2);
            result.Should().ContainEquivalentOf(item1, options => options.Excluding(o => o.DomainEvents));
            result.Should().ContainEquivalentOf(item3, options => options.Excluding(o => o.DomainEvents));
        }

        [Fact]
        public async Task Find_WhenPredicateDoesNotMatch_ShouldReturnEmptyList()
        {
            // Arrange
            await using var context = _fixture.CreateContext();
            var repository = new Repository<Item>(context);
            var item1 = new Item(Guid.NewGuid(), _fixture.TenantId, "An Item", "SKU-A", 1);
            await SeedDatabaseAsync(item1);

            // Act
            var result = await repository.Find(i => i.Name == "NonExistentName").ToListAsync();

            // Assert
            result.Should().BeEmpty();
        }

        [Fact]
        public async Task AddAsync_ShouldAddItemToDatabase()
        {
            // Arrange
            await using var context = _fixture.CreateContext();
            var repository = new Repository<Item>(context);
            var newItem = new Item(Guid.NewGuid(), _fixture.TenantId, "New Item", "SKU-NEW", 20);

            // Act
            await repository.AddAsync(newItem);
            await context.SaveChangesAsync();

            // Assert
            var result = await context.Items.FindAsync(newItem.Id);
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(newItem, options => options.Excluding(o => o.DomainEvents));
        }

        [Fact]
        public async Task Update_ShouldChangeEntityStateToModified()
        {
            // Arrange
            await using var context = _fixture.CreateContext();
            var repository = new Repository<Item>(context);
            var item = new Item(Guid.NewGuid(), _fixture.TenantId, "Original Name", "SKU-O", 10);
            await SeedDatabaseAsync(item);

            context.Entry(item).State = EntityState.Detached;

            var updatedItem = new Item(item.Id, _fixture.TenantId, "Updated Name", "SKU-O", 10);

            // Act
            repository.Update(updatedItem);

            // Assert
            var entry = context.Entry(updatedItem);
            entry.State.Should().Be(EntityState.Modified);
        }

        [Fact]
        public async Task Remove_ShouldRemoveItemFromDatabase()
        {
            // Arrange
            await using var context = _fixture.CreateContext();
            var repository = new Repository<Item>(context);
            var itemToRemove = new Item(Guid.NewGuid(), _fixture.TenantId, "To Be Deleted", "SKU-DEL", 1);
            await SeedDatabaseAsync(itemToRemove);

            // Act
            repository.Remove(itemToRemove);
            await context.SaveChangesAsync();

            // Assert
            var result = await context.Items.FindAsync(itemToRemove.Id);
            result.Should().BeNull();
        }
    }
}
