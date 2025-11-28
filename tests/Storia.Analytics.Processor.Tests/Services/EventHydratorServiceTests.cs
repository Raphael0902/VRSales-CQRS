using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.Logging;
using Moq;
using Storia.Analytics.Processor.Abstractions;
using Storia.Analytics.Processor.Models;
using Storia.Analytics.Processor.Services;
using Storia.Analytics.Processor.Services.Transformations;
using Xunit;

namespace Storia.Analytics.Processor.Tests.Services
{
    public class EventHydratorTests
    {
        private readonly Mock<ILogger<EventHydrator>> _mockLogger;
        private readonly Mock<TransformationStrategyRegistry> _mockRegistry;
        private readonly EventHydrator _eventHydrator;

        public EventHydratorTests()
        {
            _mockLogger = new Mock<ILogger<EventHydrator>>();
            _mockRegistry = new Mock<TransformationStrategyRegistry>(new List<IEventTransformationStrategy>());
            _eventHydrator = new EventHydrator(_mockLogger.Object, _mockRegistry.Object);
        }

        private AnalyticsEventEnvelope CreateEnvelope(string eventType, object payload)
        {
            var jsonPayload = JsonSerializer.Serialize(payload);
            return new AnalyticsEventEnvelope(eventType, JsonNode.Parse(jsonPayload)!.AsObject(), DateTime.UtcNow);
        }

        [Fact]
        public void HydrateBatch_WithValidOrderCreatedEvent_TransformsToFactSaleAndRawEvent()
        {
            // Arrange
            var eventId = Guid.NewGuid();
            var orderId = Guid.NewGuid();
            var customerId = Guid.NewGuid();
            var productId = Guid.NewGuid();
            var occurredOn = DateTime.UtcNow;

            var payload = new
            {
                EventId = eventId,
                OccurredOn = occurredOn,
                OrderId = orderId,
                CustomerId = customerId,
                OrderDate = occurredOn,
                OrderLines = new[]
                {
                    new { ProductId = productId, Quantity = 2, UnitPrice = 10.0m, Discount = 0m }
                }
            };

            var envelope = CreateEnvelope("OrderCreatedEvent", payload);
            var mockStrategy = new Mock<IEventTransformationStrategy>();

            var factSale = new FactSale { OrderId = orderId, CustomerId = customerId, ProductId = productId, Quantity = 2, UnitPrice = 10.0m, TotalAmount = 20.0m };
            mockStrategy.Setup(s => s.Transform(It.IsAny<JsonObject>())).Returns(new[] { factSale });

            _mockRegistry.Setup(r => r.GetStrategy("OrderCreatedEvent")).Returns(mockStrategy.Object);

            // Act
            var (sales, rawEvents) = _eventHydrator.HydrateBatch(new[] { envelope });

            // Assert
            Assert.Single(sales);
            Assert.Single(rawEvents);
            Assert.Equal(orderId, sales[0].OrderId);
            Assert.Equal(eventId, rawEvents[0].EventId);
            Assert.Equal("OrderCreatedEvent", rawEvents[0].EventType);
        }

        [Fact]
        public void HydrateBatch_WithUnknownEventType_TransformsToRawEventOnly()
        {
            // Arrange
             var eventId = Guid.NewGuid();
            var occurredOn = DateTime.UtcNow;
            var payload = new { EventId = eventId, OccurredOn = occurredOn, Data = "some-data" };
            var envelope = CreateEnvelope("UnknownEvent", payload);

            _mockRegistry.Setup(r => r.GetStrategy("UnknownEvent")).Returns((IEventTransformationStrategy)null);

            // Act
            var (sales, rawEvents) = _eventHydrator.HydrateBatch(new[] { envelope });

            // Assert
            Assert.Empty(sales);
            Assert.Single(rawEvents);
            Assert.Equal(eventId, rawEvents[0].EventId);
        }

        [Fact]
        public void HydrateBatch_WithEmptyBatch_ReturnsEmptyLists()
        {
            // Act
            var (sales, rawEvents) = _eventHydrator.HydrateBatch(new List<AnalyticsEventEnvelope>());

            // Assert
            Assert.Empty(sales);
            Assert.Empty(rawEvents);
        }

        [Fact]
        public void HydrateBatch_EventMissingRequiredRawFields_SkipsRawEventAndLogsWarning()
        {
            // Arrange
            // Payload is missing EventId and OccurredOn
            var payload = new { OrderId = Guid.NewGuid() };
            var envelope = CreateEnvelope("OrderCreatedEvent", payload);

            var mockStrategy = new Mock<IEventTransformationStrategy>();
            mockStrategy.Setup(s => s.Transform(It.IsAny<JsonObject>())).Returns(new[] { new FactSale() });
            _mockRegistry.Setup(r => r.GetStrategy("OrderCreatedEvent")).Returns(mockStrategy.Object);

            // Act
            var (sales, rawEvents) = _eventHydrator.HydrateBatch(new[] { envelope });

            // Assert
            Assert.NotEmpty(sales); // Transformation can still happen
            Assert.Empty(rawEvents);  // But raw event cannot be created
            _mockLogger.Verify(
                x => x.Log(
                    LogLevel.Warning,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("is missing required fields")),
                    null,
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.Once);
        }

        [Fact]
        public void HydrateBatch_TransformationStrategyThrowsException_SkipsStructuredAndLogsError()
        {
            // Arrange
            var eventId = Guid.NewGuid();
            var occurredOn = DateTime.UtcNow;
            var payload = new { EventId = eventId, OccurredOn = occurredOn };
            var envelope = CreateEnvelope("ProblematicEvent", payload);

            var mockStrategy = new Mock<IEventTransformationStrategy>();
            mockStrategy.Setup(s => s.Transform(It.IsAny<JsonObject>())).Throws(new InvalidOperationException("Transformation failed!"));
            _mockRegistry.Setup(r => r.GetStrategy("ProblematicEvent")).Returns(mockStrategy.Object);

            // Act
            var (sales, rawEvents) = _eventHydrator.HydrateBatch(new[] { envelope });

            // Assert
            Assert.Empty(sales); // Transformation fails
            Assert.Single(rawEvents); // Raw event is still created
             _mockLogger.Verify(
                x => x.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Failed to hydrate event")),
                    It.IsAny<InvalidOperationException>(),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.Once);
        }

        [Fact]
        public void HydrateBatch_WithMixedEvents_ProcessesAllCorrectly()
        {
            // Arrange
            var orderPayload = new { EventId = Guid.NewGuid(), OccurredOn = DateTime.UtcNow, OrderId = Guid.NewGuid(), CustomerId = Guid.NewGuid(), OrderDate = DateTime.UtcNow, OrderLines = new[] { new { ProductId = Guid.NewGuid(), Quantity = 1, UnitPrice = 1.0m, Discount = 0m } } };
            var unknownPayload = new { EventId = Guid.NewGuid(), OccurredOn = DateTime.UtcNow, Data = "data" };
            var problematicPayload = new { EventId = Guid.NewGuid(), OccurredOn = DateTime.UtcNow };

            var orderEnvelope = CreateEnvelope("OrderCreatedEvent", orderPayload);
            var unknownEnvelope = CreateEnvelope("UnknownEvent", unknownPayload);
            var problematicEnvelope = CreateEnvelope("ProblematicEvent", problematicPayload);

            var mockOrderStrategy = new Mock<IEventTransformationStrategy>();
            mockOrderStrategy.Setup(s => s.Transform(It.IsAny<JsonObject>())).Returns(new[] { new FactSale() });

            var mockProblematicStrategy = new Mock<IEventTransformationStrategy>();
            mockProblematicStrategy.Setup(s => s.Transform(It.IsAny<JsonObject>())).Throws(new Exception());

            _mockRegistry.Setup(r => r.GetStrategy("OrderCreatedEvent")).Returns(mockOrderStrategy.Object);
            _mockRegistry.Setup(r => r.GetStrategy("UnknownEvent")).Returns((IEventTransformationStrategy)null);
            _mockRegistry.Setup(r => r.GetStrategy("ProblematicEvent")).Returns(mockProblematicStrategy.Object);

            var envelopes = new[] { orderEnvelope, unknownEnvelope, problematicEnvelope };

            // Act
            var (sales, rawEvents) = _eventHydrator.HydrateBatch(envelopes);

            // Assert
            Assert.Single(sales);

            Assert.Equal(3, rawEvents.Count);
        }
    }
}
