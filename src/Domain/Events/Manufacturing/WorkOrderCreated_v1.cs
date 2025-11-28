/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using StorIA.Core.Domain.Attributes;
using StorIA.Core.Domain.Enums;

namespace StorIA.Core.Domain.Events.Manufacturing
{
    /// <summary>
    /// Event raised when a new work order is created for production.
    /// </summary>
    [EventVersion(1)]
    public class WorkOrderCreated_v1 : IDomainEvent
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
        /// Gets the human-readable work order number.
        /// </summary>
        public string WorkOrderNumber { get; set; }

        /// <summary>
        /// Gets the identifier of the Bill of Materials used.
        /// </summary>
        public Guid BOMId { get; set; }

        /// <summary>
        /// Gets the identifier of the finished good to be produced.
        /// </summary>
        public Guid FinishedGoodId { get; set; }

        /// <summary>
        /// Gets the target quantity to produce.
        /// </summary>
        public decimal QuantityToProduce { get; set; }

        /// <summary>
        /// Gets the expected completion date.
        /// </summary>
        public DateTime DueDate { get; set; }

        /// <summary>
        /// Gets the initial status of the work order.
        /// </summary>
        public WorkOrderStatus InitialStatus { get; set; }

        /// <summary>
        /// Gets the optional identifier of the sales order triggering this production.
        /// </summary>
        public Guid? SalesOrderId { get; set; }

        /// <summary>
        /// Gets the unique event identifier.
        /// </summary>
        public Guid EventId { get; set; }

        /// <summary>
        /// Gets the UTC timestamp when the event occurred.
        /// </summary>
        public DateTime OccurredOn { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="WorkOrderCreated_v1"/> class.
        /// </summary>
        public WorkOrderCreated_v1(
            Guid aggregateId,
            Guid tenantId,
            string workOrderNumber,
            Guid bomId,
            Guid finishedGoodId,
            decimal quantityToProduce,
            DateTime dueDate,
            Guid? salesOrderId)
        {
            AggregateId = aggregateId;
            TenantId = tenantId;
            WorkOrderNumber = workOrderNumber;
            BOMId = bomId;
            FinishedGoodId = finishedGoodId;
            QuantityToProduce = quantityToProduce;
            DueDate = dueDate;
            InitialStatus = WorkOrderStatus.Planned;
            SalesOrderId = salesOrderId;
            EventId = Guid.NewGuid();
            OccurredOn = DateTime.UtcNow;
        }
    }
}
