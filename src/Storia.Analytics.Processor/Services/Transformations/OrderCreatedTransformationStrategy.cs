using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;

using Microsoft.Extensions.Logging;

using Storia.Analytics.Processor.Abstractions;
using Storia.Analytics.Processor.Models;

namespace Storia.Analytics.Processor.Services.Transformations
{
    /// <summary>
    /// Strategy for transforming `OrderCreatedEvent` domain events into `FactSale` analytical records.
    /// Handles the "explosion" of a single order into multiple sales fact lines (one per order line item).
    /// </summary>
    public class OrderCreatedTransformationStrategy : IEventTransformationStrategy
    {
        private readonly ILogger<OrderCreatedTransformationStrategy> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrderCreatedTransformationStrategy"/> class.
        /// </summary>
        /// <param name="logger">Logger for diagnostic warnings.</param>
        public OrderCreatedTransformationStrategy(ILogger<OrderCreatedTransformationStrategy> logger)
        {
            _logger = logger;
        }

        /// <inheritdoc/>
        public string EventType => "OrderCreatedEvent";

        /// <inheritdoc/>
        /// <remarks>
        /// Performs a manual JSON traversal to extract order lines.
        /// Validates essential foreign keys (OrderId, CustomerId) before processing.
        /// </remarks>
        /// <returns>
        /// A collection of <see cref="FactSale"/> objects, one for each valid line item in the order.
        /// Returns an empty collection if validation fails or no lines exist.
        /// </returns>
        public IEnumerable<object> Transform(JsonObject payload)
        {
            // Robust extraction with null-coalescing defaults
            var orderId = payload["OrderId"]?.GetValue<Guid>() ?? Guid.Empty;
            var customerId = payload["CustomerId"]?.GetValue<Guid>() ?? Guid.Empty;
            var orderDate = payload["OrderDate"]?.GetValue<DateTime>() ?? DateTime.MinValue;

            // Invariant Check: Facts must have valid dimensions.
            if (orderId == Guid.Empty || customerId == Guid.Empty)
            {
                _logger.LogWarning("OrderCreatedEvent payload is missing OrderId or CustomerId. Cannot transform to FactSale.");
                return Enumerable.Empty<FactSale>();
            }

            var orderLines = payload["OrderLines"]?.AsArray();
            if (orderLines == null) return Enumerable.Empty<FactSale>();

            return orderLines.Select(line =>
            {
                var lineNode = line?.AsObject();
                if (lineNode == null) return null;

                return new FactSale
                {
                    OrderId = orderId,
                    CustomerId = customerId,
                    SaleDate = orderDate,
                    ProductId = lineNode["ProductId"]?.GetValue<Guid>() ?? Guid.Empty,
                    Quantity = lineNode["Quantity"]?.GetValue<int>() ?? 0,
                    UnitPrice = lineNode["UnitPrice"]?.GetValue<decimal>() ?? 0m,
                    TotalAmount = (lineNode["Quantity"]?.GetValue<int>() ?? 0) * (lineNode["UnitPrice"]?.GetValue<decimal>() ?? 0m),
                    DiscountAmount = lineNode["Discount"]?.GetValue<decimal>() ?? 0m,
                };
            })
            // Filter out invalid lines (e.g., missing ProductId) to ensure data quality
            .Where(sale => sale != null && sale.ProductId != Guid.Empty)
            .Select(sale => sale!)
            .ToList();
        }
    }
}
