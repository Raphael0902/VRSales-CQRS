using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StorIA.Core.Domain.Entities;
using Xunit;

namespace StorIA.Infrastructure.Persistence.EntityFrameworkCore.Tests
{
    public class AppDbContextTests : IClassFixture<DatabaseFixture>
    {
        private readonly DatabaseFixture _fixture;

        public AppDbContextTests(DatabaseFixture fixture)
        {
            _fixture = fixture;
        }

        [Fact]
        public async Task GlobalQueryFilter_Should_IsolateDataBetweenTenants()
        {
            // Arrange
            var tenantA_Id = Guid.NewGuid();
            var tenantB_Id = Guid.NewGuid();

            // Seed data using a context that can see all tenants
            await using (var seedContext = _fixture.CreateContext())
            {
                seedContext.Items.Add(new Item(Guid.NewGuid(), tenantA_Id, "Item A", "SKU-A", 0));
                seedContext.Items.Add(new Item(Guid.NewGuid(), tenantB_Id, "Item B", "SKU-B", 0));
                await seedContext.SaveChangesAsync();
            }

            // Act & Assert for Tenant A
            _fixture.UserResolverServiceMock.Setup(s => s.GetTenantId()).Returns(tenantA_Id);
            await using (var contextForTenantA = _fixture.CreateContext())
            {
                var itemsForTenantA = await contextForTenantA.Items.ToListAsync();

                itemsForTenantA.Should().HaveCount(1);
                itemsForTenantA.First().Name.Should().Be("Item A");
            }

            // Act & Assert for Tenant B
            _fixture.UserResolverServiceMock.Setup(s => s.GetTenantId()).Returns(tenantB_Id);
            await using (var contextForTenantB = _fixture.CreateContext())
            {
                var itemsForTenantB = await contextForTenantB.Items.ToListAsync();

                itemsForTenantB.Should().HaveCount(1);
                itemsForTenantB.First().Name.Should().Be("Item B");
            }

            // Act & Assert for an unrelated Tenant
            _fixture.UserResolverServiceMock.Setup(s => s.GetTenantId()).Returns(Guid.NewGuid());
            await using (var contextForOtherTenant = _fixture.CreateContext())
            {
                var itemsForOtherTenant = await contextForOtherTenant.Items.ToListAsync();
                itemsForOtherTenant.Should().BeEmpty();
            }
        }
    }
}
