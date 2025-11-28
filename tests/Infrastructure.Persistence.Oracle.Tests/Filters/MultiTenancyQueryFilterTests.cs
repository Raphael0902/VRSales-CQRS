using Bogus;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;
using StorIA.Infrastructure.Persistence.Oracle;
using StorIA.Infrastructure.Persistence.Oracle.Tests.Fixtures;
using Xunit;

public class MultiTenancyQueryFilterTests : IClassFixture<OracleTestContainerFixture>
{
    private readonly OracleTestContainerFixture _fixture;
    private readonly string _connectionString;

    public MultiTenancyQueryFilterTests(OracleTestContainerFixture fixture)
    {
        _fixture = fixture;
        _connectionString = $"Data Source={_fixture.Container.Hostname}:{_fixture.Container.GetMappedPublicPort(1_521)}/FREEPDB1;User Id=SYSTEM;Password=storia_test;";

        // Ensure clean slate
        var options = new DbContextOptionsBuilder<OracleDbContext>().UseOracle(_connectionString).Options;
        using var context = new OracleDbContext(options, null!, null!);
        context.Database.EnsureDeleted();
        context.Database.Migrate();
    }

    private Faker<Item> GetItemGenerator(Guid tenantId)
    {
        return new Faker<Item>()
            .CustomInstantiator(f => new Item(
                Guid.NewGuid(),
                tenantId,
                f.Commerce.ProductName(),
                f.Commerce.Ean13(),
                f.Random.Number(1, 100)
            ));
    }

    [Fact]
    public async Task GivenMultipleTenants_WhenQuerying_ShouldReturnOnlyDataForCurrentTenant()
    {
        // Arrange
        var tenant1Id = Guid.NewGuid();
        var tenant2Id = Guid.NewGuid();

        var tenant1Items = GetItemGenerator(tenant1Id).Generate(3);
        var tenant2Items = GetItemGenerator(tenant2Id).Generate(2);

        var mockUserResolver = new Mock<IUserResolverService>();
        mockUserResolver.Setup(s => s.GetTenantId()).Returns(tenant1Id);

        var options = new DbContextOptionsBuilder<OracleDbContext>()
            .UseOracle(_connectionString)
                        .Options;

        await using var arrangeContext = new OracleDbContext(options, null!, null!);
        await arrangeContext.Set<Item>().AddRangeAsync(tenant1Items);
        await arrangeContext.Set<Item>().AddRangeAsync(tenant2Items);
        await arrangeContext.SaveChangesAsync();

        await using var actContext = new OracleDbContext(options, mockUserResolver.Object, null!);

        // Act
        var itemsForTenant1 = await actContext.Set<Item>().ToListAsync();

        // Assert
        itemsForTenant1.Should().HaveCount(3);
        itemsForTenant1.Should().OnlyContain(i => i.TenantId == tenant1Id);
    }
}
