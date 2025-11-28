/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using StorIA.Core.Domain.Attributes;

namespace StorIA.Core.Domain.Events.Manufacturing
{
    /// <summary>
    /// Event raised when a finished good is produced from a work order.
    /// </summary>
    [EventVersion(1)]
    public class FinishedGoodProduced_v1 : IDomainEvent
    {
        /// <summary>
        /// Gets the unique identifier of the Work Order.
        /// </summary>
        public Guid AggregateId { get; set; }

        /// <summary>
        /// Gets the tenant identifier.
        /// </summary>
        public Guid TenantId { get; set; }

        /// <summary>
        /// Gets the identifier of the finished good item.
        /// </summary>
        public Guid FinishedGoodId { get; set; }

        /// <summary>
        /// Gets the quantity produced.
        /// </summary>
        public decimal QuantityProduced { get; set; }

        /// <summary>
        /// Gets the unit of measure (e.g., "PCS", "KG").
        /// </summary>
        public string UnitOfMeasure { get; set; }

        /// <summary>
        /// Gets the timestamp when production was completed.
        /// </summary>
        public DateTime ProducedAt { get; set; }

        /// <summary>
        /// Gets the identifier of the user who recorded the production.
        /// </summary>
        public Guid ProducedByUserId { get; set; }

        /// <summary>
        /// Gets the unique event identifier.
        /// </summary>
        public Guid EventId { get; set; }

        /// <summary>
        /// Gets the UTC timestamp when the event occurred.
        /// </summary>
        public DateTime OccurredOn { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="FinishedGoodProduced_v1"/> class.
        /// </summary>
        public FinishedGoodProduced_v1(
            Guid aggregateId,
            Guid tenantId,
            Guid finishedGoodId,
            decimal quantityProduced,
            string unitOfMeasure,
            Guid producedByUserId)
        {
            AggregateId = aggregateId;
            TenantId = tenantId;
            FinishedGoodId = finishedGoodId;
            QuantityProduced = quantityProduced;
            UnitOfMeasure = unitOfMeasure;
            ProducedAt = DateTime.UtcNow;
            ProducedByUserId = producedByUserId;
            EventId = Guid.NewGuid();
            OccurredOn = DateTime.UtcNow;
        }
    }
}
