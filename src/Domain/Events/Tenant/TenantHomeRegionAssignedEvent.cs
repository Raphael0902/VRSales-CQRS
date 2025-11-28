using System;

namespace StorIA.Core.Domain.Events.Tenant
{
    /// <summary>
    /// Event raised when a specific home region is assigned to a tenant.
    /// </summary>
    /// <remarks>
    /// This event is used to enforce data residency policies.
    /// It confirms that the tenant's data is bound to a specific geographical location.
    /// </remarks>
    public class TenantHomeRegionAssignedEvent : IDomainEvent
    {
        /// <summary>
        /// Gets the unique identifier of the event.
        /// </summary>
        public Guid EventId { get; private set; }

        /// <summary>
        /// Gets the unique identifier of the tenant.
        /// </summary>
        public Guid AggregateId { get; private set; }

        /// <summary>
        /// Gets the region code (e.g., "us-east-1", "eu-west-1") assigned to the tenant.
        /// </summary>
        public string HomeRegion { get; private set; }

        /// <summary>
        /// Gets the UTC timestamp when the event occurred.
        /// </summary>
        public DateTime OccurredOn { get; private set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="TenantHomeRegionAssignedEvent"/> class.
        /// </summary>
        /// <param name="aggregateId">The tenant identifier.</param>
        /// <param name="homeRegion">The region code.</param>
        public TenantHomeRegionAssignedEvent(Guid aggregateId, string homeRegion)
        {
            EventId = Guid.NewGuid();
            AggregateId = aggregateId;
            HomeRegion = homeRegion;
            OccurredOn = DateTime.UtcNow;
        }
    }
}
