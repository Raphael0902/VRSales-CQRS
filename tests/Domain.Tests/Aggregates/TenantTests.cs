using System;
using Xunit;
using FluentAssertions;
using StorIA.Core.Domain.Entities.Aggregates;
using StorIA.Core.Domain.Events.Tenant;
using System.Linq;

namespace StorIA.Core.Domain.Tests.Aggregates
{
    public class TenantTests
    {
        [Fact]
        public void Create_With_Valid_Parameters_Should_Create_Tenant_And_Raise_TenantCreatedEvent()
        {
            // Arrange
            var name = "Test Tenant";
            var homeRegion = "us-east-1";

            // Act
            var tenant = Tenant.Create(name, homeRegion);

            // Assert
            tenant.Id.Should().NotBeEmpty();
            tenant.Name.Should().Be(name);
            tenant.HomeRegion.Should().Be(homeRegion);
            tenant.IsActive.Should().BeTrue();
            tenant.Version.Should().Be(1);

            var createdEvent = tenant.GetUncommittedEvents().Single().Should().BeOfType<TenantCreatedEvent>().Subject;
            createdEvent.AggregateId.Should().Be(tenant.Id);
            createdEvent.Name.Should().Be(name);
            createdEvent.HomeRegion.Should().Be(homeRegion);
        }

        [Fact]
        public void AssignHomeRegion_Should_Update_HomeRegion_And_Raise_TenantHomeRegionAssignedEvent()
        {
            // Arrange
            var tenant = Tenant.Create("Test Tenant", "us-east-1");
            tenant.MarkEventsAsCommitted();
            var newRegion = "eu-west-1";

            // Act
            tenant.AssignHomeRegion(newRegion);

            // Assert
            tenant.HomeRegion.Should().Be(newRegion);
            tenant.Version.Should().Be(2);

            var assignedEvent = tenant.GetUncommittedEvents().Single().Should().BeOfType<TenantHomeRegionAssignedEvent>().Subject;
            assignedEvent.HomeRegion.Should().Be(newRegion);
        }
    }
}
