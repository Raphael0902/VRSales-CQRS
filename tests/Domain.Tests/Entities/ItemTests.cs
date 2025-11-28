using System;
using System.Linq;
using StorIA.Core.Domain.Entities;
using StorIA.Core.Domain.Events;
using Xunit;
using FluentAssertions;

namespace StorIA.Core.Domain.Tests.Entities
{
    public class ItemTests
    {
        private readonly Guid _tenantId = Guid.NewGuid();
        private readonly Guid _userId = Guid.NewGuid();

        // Test Factory for consistent Item creation
        private Item CreateTestItem(int initialQuantity = 100)
        {
            return new Item(Guid.NewGuid(), _tenantId, "Test Item", "SKU-001", initialQuantity);
        }

        [Fact]
        public void Constructor_With_Valid_Parameters_Should_Create_Item_And_Raise_ItemCreatedEvent()
        {
            // Arrange
            var itemId = Guid.NewGuid();
            var tenantId = Guid.NewGuid();
            var name = "New Awesome Item";
            var sku = "SKU-NEW-001";
            var initialQuantity = 50;

            // Act
            var item = new Item(itemId, tenantId, name, sku, initialQuantity);

            // Assert
            item.Id.Should().Be(itemId);
            item.TenantId.Should().Be(tenantId);
            item.Name.Should().Be(name);
            item.Sku.Should().Be(sku);
            item.Quantity.Should().Be(initialQuantity);
            item.IsDeleted.Should().BeFalse();
            item.Version.Should().Be(1);

            var uncommittedEvents = item.GetUncommittedEvents();
            uncommittedEvents.Should().HaveCount(1);
            var createdEvent = uncommittedEvents.First().Should().BeOfType<ItemCreatedEvent>().Subject;

            createdEvent.AggregateId.Should().Be(itemId);
            createdEvent.TenantId.Should().Be(tenantId);
            createdEvent.Name.Should().Be(name);
            createdEvent.Sku.Should().Be(sku);
            createdEvent.InitialQuantity.Should().Be(initialQuantity);
        }

        [Theory]
        [InlineData("00000000-0000-0000-0000-000000000000", "c178a514-60a3-4153-b0e2-198d55fe1a87", "Valid Name", "Valid SKU", 10)] // Empty ItemId
        [InlineData("a7e8e5e8-0a4f-4b7b-9c7e-0d6d5d5a1b3b", "00000000-0000-0000-0000-000000000000", "Valid Name", "Valid SKU", 10)] // Empty TenantId
        [InlineData("a7e8e5e8-0a4f-4b7b-9c7e-0d6d5d5a1b3b", "c178a514-60a3-4153-b0e2-198d55fe1a87", " ", "Valid SKU", 10)] // Empty Name
        [InlineData("a7e8e5e8-0a4f-4b7b-9c7e-0d6d5d5a1b3b", "c178a514-60a3-4153-b0e2-198d55fe1a87", "Valid Name", null, 10)] // Empty Sku
        [InlineData("a7e8e5e8-0a4f-4b7b-9c7e-0d6d5d5a1b3b", "c178a514-60a3-4153-b0e2-198d55fe1a87", "Valid Name", "Valid SKU", -1)] // Negative Quantity
        public void Constructor_With_Invalid_Parameters_Should_Throw_ArgumentException(string id, string tenantId, string name, string sku, int qty)
        {
            // Arrange
            var itemId = Guid.Parse(id);
            var tenantIdGuid = Guid.Parse(tenantId);

            // Act & Assert
            Action act = () => new Item(itemId, tenantIdGuid, name, sku, qty);
            act.Should().Throw<ArgumentException>();
        }

        [Fact]
        public void IncreaseStock_With_Positive_Quantity_Should_Update_Quantity_And_Raise_StockIncreasedEvent()
        {
            // Arrange
            var item = CreateTestItem();
            var initialQty = item.Quantity;
            var increaseAmount = 10;

            // Act
            item.IncreaseStock(increaseAmount, _userId, "Restock");

            // Assert
            item.Quantity.Should().Be(initialQty + increaseAmount);
            item.Version.Should().Be(2); // 1 (Created) + 1 (Increased)
            var increasedEvent = item.GetUncommittedEvents().Last().Should().BeOfType<StockIncreasedEvent>().Subject;
            increasedEvent.AggregateId.Should().Be(item.Id);
            increasedEvent.Quantity.Should().Be(increaseAmount);
            increasedEvent.UserId.Should().Be(_userId);
            increasedEvent.Observations.Should().Be("Restock");
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-10)]
        public void IncreaseStock_With_Zero_Or_Negative_Quantity_Should_Throw_ArgumentException(int amount)
        {
            // Arrange
            var item = CreateTestItem();

            // Act & Assert
            Action act = () => item.IncreaseStock(amount, _userId, "Invalid");
            act.Should().Throw<ArgumentException>();
        }

        [Fact]
        public void DecreaseStock_With_Sufficient_Stock_Should_Update_Quantity_And_Raise_StockDecreasedEvent()
        {
            // Arrange
            var item = CreateTestItem(100);
            var decreaseAmount = 30;

            // Act
            item.DecreaseStock(decreaseAmount, _userId, "Sale");

            // Assert
            item.Quantity.Should().Be(70);
            item.Version.Should().Be(2);
            var decreasedEvent = item.GetUncommittedEvents().Last().Should().BeOfType<StockDecreasedEvent>().Subject;
            decreasedEvent.Quantity.Should().Be(decreaseAmount);
        }

        [Fact]
        public void DecreaseStock_Below_Threshold_Should_Raise_Both_Decreased_And_BelowThreshold_Events()
        {
            // Arrange
            var item = CreateTestItem(25); // Start above threshold (20)
            var decreaseAmount = 10; // Will go to 15, below threshold

            // Act
            item.DecreaseStock(decreaseAmount, _userId, "Sale");

            // Assert
            item.Quantity.Should().Be(15);
            item.Version.Should().Be(3); // 1 (Created) + 1 (Decreased) + 1 (Threshold)

            var uncommittedEvents = item.GetUncommittedEvents();
            uncommittedEvents.Should().HaveCount(3);
            uncommittedEvents.OfType<StockDecreasedEvent>().Should().HaveCount(1);

            var thresholdEvent = uncommittedEvents.OfType<ItemStockBelowThresholdEvent>().Single();
            thresholdEvent.CurrentQuantity.Should().Be(15);
        }

        [Fact]
        public void DecreaseStock_When_Already_Below_Threshold_Should_Only_Raise_Decreased_Event()
        {
            // Arrange
            var item = CreateTestItem(18); // Start below threshold
            var decreaseAmount = 5;

            // Act
            item.DecreaseStock(decreaseAmount, _userId, "Sale");

            // Assert
            item.Quantity.Should().Be(13);
            item.Version.Should().Be(2); // 1 (Created) + 1 (Decreased)

            var uncommittedEvents = item.GetUncommittedEvents();
            uncommittedEvents.Should().HaveCount(2);
            uncommittedEvents.OfType<StockDecreasedEvent>().Should().HaveCount(1);
            uncommittedEvents.OfType<ItemStockBelowThresholdEvent>().Should().BeEmpty();
        }

        [Fact]
        public void DecreaseStock_With_Insufficient_Stock_Should_Throw_InvalidOperationException()
        {
            // Arrange
            var item = CreateTestItem(10);
            var decreaseAmount = 20;

            // Act & Assert
            Action act = () => item.DecreaseStock(decreaseAmount, _userId, "Sale");
            act.Should().Throw<InvalidOperationException>().WithMessage("Insufficient stock to perform the operation.");
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-20)]
        public void DecreaseStock_With_Zero_Or_Negative_Quantity_Should_Throw_ArgumentException(int amount)
        {
            // Arrange
            var item = CreateTestItem();

            // Act & Assert
            Action act = () => item.DecreaseStock(amount, _userId, "Invalid");
            act.Should().Throw<ArgumentException>();
        }

        [Fact]
        public void UpdateName_With_New_Valid_Name_Should_Update_Name_And_Raise_ItemNameUpdatedEvent()
        {
            // Arrange
            var item = CreateTestItem();
            var newName = "Updated Test Item";

            // Act
            item.UpdateName(newName);

            // Assert
            item.Name.Should().Be(newName);
            item.Version.Should().Be(2);
            var updatedEvent = item.GetUncommittedEvents().Last().Should().BeOfType<ItemNameUpdatedEvent>().Subject;
            updatedEvent.NewName.Should().Be(newName);
        }

        [Theory]
        [InlineData(null)]
        [InlineData(" ")]
        [InlineData("Test Item")] // Same name
        public void UpdateName_With_Invalid_Or_Same_Name_Should_Do_Nothing(string newName)
        {
            // Arrange
            var item = CreateTestItem();
            var initialVersion = item.Version;

            // Act
            item.UpdateName(newName);

            // Assert
            item.Name.Should().Be("Test Item");
            item.Version.Should().Be(initialVersion);
            item.GetUncommittedEvents().Should().HaveCount(1); // Only the created event
        }

        [Fact]
        public void Delete_When_Not_Deleted_Should_Set_Flag_And_Raise_ItemDeletedEvent()
        {
            // Arrange
            var item = CreateTestItem();

            // Act
            item.Delete();

            // Assert
            item.IsDeleted.Should().BeTrue();
            item.Version.Should().Be(2);
            item.GetUncommittedEvents().Last().Should().BeOfType<ItemDeletedEvent>();
        }

        [Fact]
        public void Delete_When_Already_Deleted_Should_Do_Nothing()
        {
            // Arrange
            var item = CreateTestItem();
            item.Delete(); // First delete
            var versionAfterDelete = item.Version;
            var eventCountAfterDelete = item.GetUncommittedEvents().Count;

            // Act
            item.Delete(); // Second delete

            // Assert
            item.IsDeleted.Should().BeTrue();
            item.Version.Should().Be(versionAfterDelete); // No version change
            item.GetUncommittedEvents().Should().HaveCount(eventCountAfterDelete); // No new events
        }
    }
}
