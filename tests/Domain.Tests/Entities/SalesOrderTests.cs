using System;
using System.Collections.Generic;
using System.Linq;
using StorIA.Core.Domain.Entities;
using StorIA.Core.Domain.Enums;
using StorIA.Core.Domain.Events;
using StorIA.Core.Domain.Events.Sales;
using Xunit;
using FluentAssertions;

namespace StorIA.Core.Domain.Tests.Entities
{
    public class SalesOrderTests
    {
        private readonly Guid _tenantId = Guid.NewGuid();
        private readonly Guid _customerId = Guid.NewGuid();
        private readonly Guid _quoteId = Guid.NewGuid();
        private readonly Guid _userId = Guid.NewGuid();
        private readonly Address _shippingAddress = new Address("Street", "City", "State", "12345", "Country");
        private readonly Address _billingAddress = new Address("Street", "City", "State", "12345", "Country");

        private SalesOrderLineItem CreateLineItem(int qty = 1, decimal price = 10.0m)
        {
            return new SalesOrderLineItem(Guid.NewGuid(), "Test Item", qty, price);
        }

        [Fact]
        public void Create_With_Valid_Parameters_Should_Create_Order_And_Raise_SalesOrderCreatedEvent()
        {
            // Arrange
            var lineItems = new List<SalesOrderLineItem> { CreateLineItem(2, 50) }; // Total 100
            var orderDate = DateTime.UtcNow;

            // Act
            var order = SalesOrder.Create(_tenantId, _customerId, _quoteId, orderDate, _shippingAddress, _billingAddress, lineItems, "TEST_CODE");

            // Assert
            order.TenantId.Should().Be(_tenantId);
            order.CustomerId.Should().Be(_customerId);
            order.QuoteId.Should().Be(_quoteId);
            order.OrderDate.Should().Be(orderDate);
            order.ShippingAddress.Should().Be(_shippingAddress);
            order.BillingAddress.Should().Be(_billingAddress);
            order.Status.Should().Be(SalesOrderStatus.PendingShipping);
            order.TotalAmount.Should().Be(100.0m);
            order.LineItems.Should().HaveCount(1);
            order.Version.Should().Be(1);
            order.DiscountCode.Should().Be("TEST_CODE");

            var createdEvent = order.GetUncommittedEvents().Single().Should().BeOfType<SalesOrderCreated_v2>().Subject;
            createdEvent.AggregateId.Should().Be(order.Id);
            createdEvent.TenantId.Should().Be(_tenantId);
            createdEvent.CustomerId.Should().Be(_customerId);
            createdEvent.LineItems.Should().HaveCount(1);
            createdEvent.DiscountCode.Should().Be("TEST_CODE");
        }

        [Fact]
        public void Create_With_No_Line_Items_Should_Throw_InvalidOperationException()
        {
            // Arrange
            var emptyLineItems = new List<SalesOrderLineItem>();

            // Act & Assert
            Action act = () => SalesOrder.Create(_tenantId, _customerId, _quoteId, DateTime.UtcNow, _shippingAddress, _billingAddress, emptyLineItems);
            act.Should().Throw<InvalidOperationException>().WithMessage("Order must have at least one item.");
        }

        [Fact]
        public void TotalAmount_Should_Correctly_Sum_All_Line_Items()
        {
            // Arrange
            var lineItems = new List<SalesOrderLineItem>
            {
                CreateLineItem(2, 10.0m), // 20
                CreateLineItem(1, 30.5m), // 30.5
                CreateLineItem(5, 5.0m)   // 25
            };

            // Act
            var order = SalesOrder.Create(_tenantId, _customerId, _quoteId, DateTime.UtcNow, _shippingAddress, _billingAddress, lineItems);

            // Assert
            order.TotalAmount.Should().Be(75.5m);
        }

        [Fact]
        public void Bill_When_Order_Is_PendingShipping_Should_Change_Status_And_Raise_Events()
        {
            // Arrange
            var lineItems = new List<SalesOrderLineItem> { CreateLineItem() };
            var order = SalesOrder.Create(_tenantId, _customerId, _quoteId, DateTime.UtcNow, _shippingAddress, _billingAddress, lineItems);
            order.MarkEventsAsCommitted();

            // Act
            order.Bill(_userId);

            // Assert
            order.Status.Should().Be(SalesOrderStatus.Billed);
            // order.Version.Should().Be(3); // 1 (Created) + 1 (Billed). Wait, Loaded from history resets version tracking? No, MarkEventsAsCommitted does not reset Version count, but clears events.
            // If created (v1), committed.
            // Then Bill (v2).

            var events = order.GetUncommittedEvents();
            events.Should().HaveCount(1);

            var billedEvent = events.OfType<SalesOrderBilledEvent>().Single();
            billedEvent.TotalAmount.Should().Be(order.TotalAmount);
            billedEvent.UserId.Should().Be(_userId);
            billedEvent.LineItems.Should().HaveCount(1);
        }

        [Theory]
        [InlineData(SalesOrderStatus.Billed)]
        [InlineData(SalesOrderStatus.Cancelled)]
        [InlineData(SalesOrderStatus.Completed)]
        public void Bill_When_Order_Is_Not_PendingShipping_Should_Throw_InvalidOperationException(SalesOrderStatus status)
        {
            // Arrange
            var order = SalesOrder.Create(_tenantId, _customerId, _quoteId, DateTime.UtcNow, _shippingAddress, _billingAddress, new List<SalesOrderLineItem> { CreateLineItem() });
            order.MarkEventsAsCommitted();

            // Manually force status change via reflection or by applying event if possible.
            // Since we can't easily force status without public setter, we'll use LoadFromHistory trick or call methods.
            // But we need to simulate loading from history.
            // LoadFromHistory clears uncommitted events.

            // Re-creating valid history
            var history = new List<IDomainEvent>
            {
                new SalesOrderCreated_v2(order.Id, _tenantId, _customerId, _quoteId, DateTime.UtcNow, _shippingAddress, _billingAddress, order.LineItems.ToList(), ""),
                new SalesOrderStatusChanged(order.Id, status) // This assumes status changed via this event
            };

            // Wait, SalesOrderStatusChanged sets status.

            var sut = new SalesOrder();
            sut.LoadFromHistory(history);

            // Act & Assert
            Action act = () => sut.Bill(_userId);
            act.Should().Throw<InvalidOperationException>().WithMessage($"Cannot bill order in status {status}.");
        }

        [Theory]
        [InlineData(SalesOrderStatus.PendingShipping)]
        [InlineData(SalesOrderStatus.Billed)] // Can we cancel billed orders? My code says: if Shipped or Completed -> throw. So Billed IS cancellable.
        public void Cancel_When_Order_Is_Cancellable_Should_Change_Status_And_Raise_Event(SalesOrderStatus initialStatus)
        {
            // Arrange
            var history = new List<IDomainEvent>
            {
                new SalesOrderCreated_v2(Guid.NewGuid(), _tenantId, _customerId, _quoteId, DateTime.UtcNow, _shippingAddress, _billingAddress, new List<SalesOrderLineItem>{CreateLineItem()}, ""),
                new SalesOrderStatusChanged(Guid.NewGuid(), initialStatus)
            };
            var sut = new SalesOrder();
            sut.LoadFromHistory(history);

            // Act
            sut.Cancel(_userId, "Customer request");

            // Assert
            sut.Status.Should().Be(SalesOrderStatus.Cancelled);

            var cancelledEvent = sut.GetUncommittedEvents().Single().Should().BeOfType<SalesOrderCancelled>().Subject;
            cancelledEvent.UserId.Should().Be(_userId);
            cancelledEvent.Reason.Should().Be("Customer request");
        }

        [Theory]
        [InlineData(SalesOrderStatus.Shipped)]
        [InlineData(SalesOrderStatus.Completed)]
        public void Cancel_When_Order_Is_Not_Cancellable_Should_Throw_InvalidOperationException(SalesOrderStatus initialStatus)
        {
            // Arrange
            var history = new List<IDomainEvent>
            {
                new SalesOrderCreated_v2(Guid.NewGuid(), _tenantId, _customerId, _quoteId, DateTime.UtcNow, _shippingAddress, _billingAddress, new List<SalesOrderLineItem>{CreateLineItem()}, ""),
                new SalesOrderStatusChanged(Guid.NewGuid(), initialStatus)
            };
            var sut = new SalesOrder();
            sut.LoadFromHistory(history);

            // Act & Assert
            Action act = () => sut.Cancel(_userId, "Test");
            act.Should().Throw<InvalidOperationException>().WithMessage("Cannot cancel an order that has already been shipped or completed.");
        }
    }
}
