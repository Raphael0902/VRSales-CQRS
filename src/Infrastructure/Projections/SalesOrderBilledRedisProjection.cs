using System;
using System.Threading.Tasks;

using Microsoft.Extensions.Logging;

using StackExchange.Redis;

using StorIA.Core.Domain.Events.Sales;

namespace StorIA.Infrastructure.Projections
{
    public class SalesOrderBilledRedisProjection : IProjection<SalesOrderBilledEvent>
    {
        private readonly IConnectionMultiplexer _redis;
        private readonly ILogger<SalesOrderBilledRedisProjection> _logger;

        public SalesOrderBilledRedisProjection(IConnectionMultiplexer redis, ILogger<SalesOrderBilledRedisProjection> logger)
        {
            _redis = redis;
            _logger = logger;
        }

        public async Task Handle(SalesOrderBilledEvent @event)
        {
            var db = _redis.GetDatabase();
            var today = DateTime.UtcNow.ToString("yyyy-MM-dd");
            var dailySalesKey = $"dashboard:sales_total:{today}";
            var uniqueOrdersKey = $"dashboard:unique_orders:{today}";

            // Use a transaction to ensure both operations succeed or fail together.
            var tran = db.CreateTransaction();

            // Increment the total sales amount for the day.
            var totalAmountTask = tran.StringIncrementAsync(dailySalesKey, (double)@event.TotalAmount);

            // Add the order ID to a set to track unique orders for the day.
            var uniqueOrderTask = tran.SetAddAsync(uniqueOrdersKey, @event.AggregateId.ToString());

            bool committed = await tran.ExecuteAsync();

            if (!committed)
            {
                _logger.LogError("Failed to execute Redis transaction for sales order {OrderId}.", @event.AggregateId);
                throw new InvalidOperationException("Redis transaction for dashboard projection failed.");
            }

            _logger.LogInformation(
                "[Read Model Projection] Successfully updated Redis dashboard keys. Daily Sales Key: '{DailyKey}', Unique Orders Key: '{UniqueKey}'",
                dailySalesKey,
                uniqueOrdersKey
            );
        }
    }
}
