using StorIA.Core.Domain.Events;
using StorIA.Core.Domain.Events.Sales;

namespace StorIA.Infrastructure.EventSourcing.Upcasting
{
    /// <summary>
    /// Upcaster for the <see cref="SalesOrderCreatedEvent"/>.
    /// Migrates version 1 to version 2 by supplying a default value for the new 'Currency' field.
    /// </summary>
    public class SalesOrderCreatedUpcaster : IUpcaster
    {
        /// <inheritdoc />
        public int FromVersion => 1;

        /// <inheritdoc />
        public int ToVersion => 2;

        /// <inheritdoc />
        public string EventTypeName => "SalesOrderCreated";

        /// <inheritdoc />
        public IDomainEvent Upcast(IDomainEvent oldEvent)
        {
            if (oldEvent is SalesOrderCreated_v1 v1)
            {
                // Mapping logic: v1 fields copy over, new v2 fields get defaults.
                return new SalesOrderCreated_v2(
                    v1.AggregateId,
                    v1.TenantId,
                    v1.CustomerId,
                    v1.QuoteId,
                    v1.OrderDate,
                    v1.ShippingAddress,
                    v1.BillingAddress,
                    v1.LineItems,
                    "N/A" // Default value for the newly introduced field in v2
                );
            }
            return oldEvent;
        }
    }
}
