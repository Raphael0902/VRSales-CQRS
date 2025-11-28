using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StorIA.Infrastructure.Persistence.MySql.Tests.TestEntities;
using Xunit;

namespace StorIA.Infrastructure.Persistence.MySql.Tests;

public class TenancyTests : MySqlTestBase
{
    [Fact]
    public async Task Entities_Are_Scoped_By_Tenant()
    {
        // Arrange
        var tenantAId = Guid.NewGuid();
        var tenantBId = Guid.NewGuid();
        var userId = Guid.NewGuid();

        var serviceProviderA = CreateServiceProviderForTenant(tenantAId, userId);
        var serviceProviderB = CreateServiceProviderForTenant(tenantBId, userId);

        // --- Tenant A creates data ---
        using (var scopeA = serviceProviderA.CreateScope())
        {
            var contextA = scopeA.ServiceProvider.GetRequiredService<MySqlDbContext>();
            var entityForTenantA = new TestEntity { Name = "Tenant A Data", TenantId = tenantAId };
            contextA.Add(entityForTenantA);
            await contextA.SaveChangesAsync();
        }

        // --- Tenant B creates data ---
        using (var scopeB = serviceProviderB.CreateScope())
        {
            var contextB = scopeB.ServiceProvider.GetRequiredService<MySqlDbContext>();
            var entityForTenantB = new TestEntity { Name = "Tenant B Data", TenantId = tenantBId };
            contextB.Add(entityForTenantB);
            await contextB.SaveChangesAsync();
        }

        // Act & Assert
        // --- Verify Tenant A can only see its data ---
        using (var scopeA = serviceProviderA.CreateScope())
        {
            var contextA = scopeA.ServiceProvider.GetRequiredService<MySqlDbContext>();
            var tenantAEntities = await contextA.Set<TestEntity>().ToListAsync();
            tenantAEntities.Should().HaveCount(1);
            tenantAEntities.First().Name.Should().Be("Tenant A Data");
        }

        // --- Verify Tenant B can only see its data ---
        using (var scopeB = serviceProviderB.CreateScope())
        {
            var contextB = scopeB.ServiceProvider.GetRequiredService<MySqlDbContext>();
            var tenantBEntities = await contextB.Set<TestEntity>().ToListAsync();
            tenantBEntities.Should().HaveCount(1);
            tenantBEntities.First().Name.Should().Be("Tenant B Data");
        }
    }
}
