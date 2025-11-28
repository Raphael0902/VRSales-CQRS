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
    /// Event raised when the status of a work order changes.
    /// </summary>
    [EventVersion(1)]
    public class WorkOrderStatusChanged_v1 : IDomainEvent
    {
        /// <summary>
        /// Gets the unique identifier of the work order.
        /// </summary>
        public Guid AggregateId { get; set; }

        /// <summary>
        /// Gets the new status of the work order.
        /// </summary>
        public WorkOrderStatus NewStatus { get; set; }

        /// <summary>
        /// Gets the optional reason for the status change.
        /// </summary>
        public string? Reason { get; set; }

        /// <summary>
        /// Gets the unique event identifier.
        /// </summary>
        public Guid EventId { get; set; }

        /// <summary>
        /// Gets the UTC timestamp when the event occurred.
        /// </summary>
        public DateTime OccurredOn { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="WorkOrderStatusChanged_v1"/> class.
        /// </summary>
        public WorkOrderStatusChanged_v1(Guid aggregateId, WorkOrderStatus newStatus, string? reason = null)
        {
            AggregateId = aggregateId;
            NewStatus = newStatus;
            Reason = reason;
            EventId = Guid.NewGuid();
            OccurredOn = DateTime.UtcNow;
        }
    }
}
