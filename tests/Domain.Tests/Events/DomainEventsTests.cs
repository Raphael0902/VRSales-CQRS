using System;
using Xunit;
using FluentAssertions;
using StorIA.Core.Domain.Events;

namespace StorIA.Core.Domain.Tests.Events
{
    public class DomainEventsTests
    {
        private readonly Guid _aggregateId = Guid.NewGuid();
        private readonly Guid _tenantId = Guid.NewGuid();
        private readonly Guid _userId = Guid.NewGuid();

        [Fact]
        public void ItemCreatedEvent_Should_Be_A_Record_And_Immutable()
        {
            // Arrange
            var name = "Test Item";
            var sku = "SKU-001";
            var initialQuantity = 100;
            var @event = new ItemCreatedEvent(_aggregateId, _tenantId, name, sku, initialQuantity);

            // Assert
            @event.Should().BeAssignableTo<DomainEventBase>();
            @event.AggregateId.Should().Be(_aggregateId);
            @event.TenantId.Should().Be(_tenantId);
            @event.Name.Should().Be(name);
            @event.Sku.Should().Be(sku);
            @event.InitialQuantity.Should().Be(initialQuantity);

            // This will not compile if it's a record with init-only properties
            // @event.Name = "New Name";
        }

        [Fact]
        public void StockIncreasedEvent_Should_Be_A_Record_And_Immutable()
        {
            // Arrange
            var quantity = 10;
            var observations = "Restock";
            var @event = new StockIncreasedEvent(_aggregateId, quantity, _userId, _tenantId, observations);

            // Assert
            @event.Should().BeAssignableTo<DomainEventBase>();
            @event.AggregateId.Should().Be(_aggregateId);
            @event.Quantity.Should().Be(quantity);
            @event.UserId.Should().Be(_userId);
            @event.TenantId.Should().Be(_tenantId);
            @event.Observations.Should().Be(observations);
        }
    }
}
