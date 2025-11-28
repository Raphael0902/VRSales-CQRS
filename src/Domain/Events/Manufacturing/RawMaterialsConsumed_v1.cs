/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using StorIA.Core.Domain.Attributes;

namespace StorIA.Core.Domain.Events.Manufacturing
{
    /// <summary>
    /// Represents a material consumed during a production process.
    /// </summary>
    /// <param name="ItemId">The identifier of the raw material item.</param>
    /// <param name="Quantity">The quantity consumed.</param>
    /// <param name="UnitOfMeasure">The unit of measure.</param>
    public record ConsumedMaterial(Guid ItemId, decimal Quantity, string UnitOfMeasure);

    /// <summary>
    /// Event raised when raw materials are consumed for a work order.
    /// </summary>
    [EventVersion(1)]
    public class RawMaterialsConsumed_v1 : IDomainEvent
    {
        /// <summary>
        /// Gets the unique identifier of the work order.
        /// </summary>
        public Guid AggregateId { get; set; }

        /// <summary>
        /// Gets the tenant identifier.
        /// </summary>
        public Guid TenantId { get; set; }

        /// <summary>
        /// Gets the list of materials consumed.
        /// </summary>
        public List<ConsumedMaterial> Materials { get; set; }

        /// <summary>
        /// Gets the timestamp when consumption occurred.
        /// </summary>
        public DateTime ConsumedAt { get; set; }

        /// <summary>
        /// Gets the identifier of the user who recorded the consumption.
        /// </summary>
        public Guid ConsumedByUserId { get; set; }

        /// <summary>
        /// Gets the unique event identifier.
        /// </summary>
        public Guid EventId { get; set; }

        /// <summary>
        /// Gets the UTC timestamp when the event occurred.
        /// </summary>
        public DateTime OccurredOn { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="RawMaterialsConsumed_v1"/> class.
        /// </summary>
        public RawMaterialsConsumed_v1(Guid aggregateId, Guid tenantId, List<ConsumedMaterial> materials, Guid consumedByUserId)
        {
            AggregateId = aggregateId;
            TenantId = tenantId;
            Materials = materials;
            ConsumedAt = DateTime.UtcNow;
            ConsumedByUserId = consumedByUserId;
            EventId = Guid.NewGuid();
            OccurredOn = DateTime.UtcNow;
        }
    }
}
