using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StorIA.Infrastructure.Persistence.MySql.Tests.TestEntities;
using Xunit;

namespace StorIA.Infrastructure.Persistence.MySql.Tests;

public class CrudTests : MySqlTestBase
{
    [Fact]
    public async Task Can_Create_And_Read_Entity()
    {
        // Arrange
        using var scope = ServiceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<MySqlDbContext>();

        var newEntity = new TestEntity { Name = "Test Create", TenantId = TenantId };

        // Act
        context.Add(newEntity);
        await context.SaveChangesAsync();

        // Assert
        var savedEntity = await context.Set<TestEntity>().FindAsync(newEntity.Id);
        savedEntity.Should().NotBeNull();
        savedEntity!.Name.Should().Be("Test Create");
    }

    [Fact]
    public async Task Can_Update_Entity()
    {
        // Arrange
        using var scope = ServiceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<MySqlDbContext>();

        var entity = new TestEntity { Name = "Test Update - Initial", TenantId = TenantId };
        context.Add(entity);
        await context.SaveChangesAsync();

        // Act
        context.Entry(entity).State = EntityState.Detached; // Detach to simulate a new request
        var entityToUpdate = await context.Set<TestEntity>().FindAsync(entity.Id);
        entityToUpdate!.Name = "Test Update - Updated";
        await context.SaveChangesAsync();

        // Assert
        var updatedEntity = await context.Set<TestEntity>().AsNoTracking().FirstOrDefaultAsync(e => e.Id == entity.Id);
        updatedEntity.Should().NotBeNull();
        updatedEntity!.Name.Should().Be("Test Update - Updated");
    }

    [Fact]
    public async Task Can_Delete_Entity()
    {
        // Arrange
        using var scope = ServiceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<MySqlDbContext>();

        var entity = new TestEntity { Name = "Test Delete", TenantId = TenantId };
        context.Add(entity);
        await context.SaveChangesAsync();

        // Act
        context.Remove(entity);
        await context.SaveChangesAsync();

        // Assert
        var deletedEntity = await context.Set<TestEntity>().FindAsync(entity.Id);
        deletedEntity.Should().BeNull();
    }
}
