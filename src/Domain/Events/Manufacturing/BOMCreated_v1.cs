/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using StorIA.Core.Domain.Attributes;
using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Domain.Events.Manufacturing
{
    /// <summary>
    /// Event raised when a new Bill of Materials (BOM) is created.
    /// </summary>
    [EventVersion(1)]
    public class BOMCreated_v1 : IDomainEvent
    {
        /// <summary>
        /// Gets the unique identifier of the BOM.
        /// </summary>
        public Guid AggregateId { get; set; }

        /// <summary>
        /// Gets the tenant identifier.
        /// </summary>
        public Guid TenantId { get; set; }

        /// <summary>
        /// Gets the name of the BOM.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets the optional description of the BOM.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Gets the identifier of the finished good this BOM produces.
        /// </summary>
        public Guid FinishedGoodId { get; set; }

        /// <summary>
        /// Gets the quantity of the finished good produced.
        /// </summary>
        public decimal QuantityProduced { get; set; }

        /// <summary>
        /// Gets the list of components required.
        /// </summary>
        public List<BillOfMaterialsLineItem> Components { get; set; }

        /// <summary>
        /// Gets the UTC date and time when the BOM was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Gets the unique event identifier.
        /// </summary>
        public Guid EventId { get; set; }

        /// <summary>
        /// Gets the UTC timestamp when the event occurred.
        /// </summary>
        public DateTime OccurredOn { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="BOMCreated_v1"/> class.
        /// </summary>
        public BOMCreated_v1(
            Guid aggregateId,
            Guid tenantId,
            string name,
            string? description,
            Guid finishedGoodId,
            decimal quantityProduced,
            List<BillOfMaterialsLineItem> components,
            DateTime createdAt)
        {
            AggregateId = aggregateId;
            TenantId = tenantId;
            Name = name;
            Description = description;
            FinishedGoodId = finishedGoodId;
            QuantityProduced = quantityProduced;
            Components = components;
            CreatedAt = createdAt;
            EventId = Guid.NewGuid();
            OccurredOn = DateTime.UtcNow;
        }
    }
}
