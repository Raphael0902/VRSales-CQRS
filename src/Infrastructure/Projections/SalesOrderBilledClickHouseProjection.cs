using System;
using System.Threading.Tasks;

using ClickHouse.Client.ADO;
using ClickHouse.Client.Copy;

using Microsoft.Extensions.Logging;

using StorIA.Core.Domain.Events.Sales;

namespace StorIA.Infrastructure.Projections
{
    public class SalesOrderBilledClickHouseProjection : IProjection<SalesOrderBilledEvent>
    {
        private readonly ClickHouseConnection _connection;
        private readonly ILogger<SalesOrderBilledClickHouseProjection> _logger;

        public SalesOrderBilledClickHouseProjection(ClickHouseConnection connection, ILogger<SalesOrderBilledClickHouseProjection> logger)
        {
            _connection = connection;
            _logger = logger;
        }

        public async Task Handle(SalesOrderBilledEvent @event)
        {
            _logger.LogInformation("Projecting SalesOrderBilledEvent {EventId} to ClickHouse.", @event.EventId);

            // Use the high-performance bulk copy interface for insertions
            using var bulkCopy = new ClickHouseBulkCopy(_connection)
            {
                DestinationTableName = "sales_analytics",
                BatchSize = 1
            };

            var record = new object[]
            {
                @event.EventId,
                @event.AggregateId, // OrderId
                @event.CustomerId,
                @event.OccurredOn,   // BilledAt
                @event.TotalAmount,
                @event.LineItems.Count
            };

            try
            {
                // Note: The table 'sales_analytics' must exist in ClickHouse with columns:
                // OrderId UUID, CustomerId UUID, BilledAt DateTime, TotalAmount Decimal(18,2), ItemCount Int32
                await bulkCopy.WriteToServerAsync(new[] { record });
                _logger.LogInformation("Successfully inserted analytics record for order {OrderId} into ClickHouse.", @event.AggregateId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to insert analytics record for order {OrderId} into ClickHouse.", @event.AggregateId);
                throw;
            }
        }
    }
}
