/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/

namespace StorIA.Core.Domain.Enums
{
    /// <summary>
    /// Represents the lifecycle states of a <see cref="StorIA.Core.Domain.Entities.WorkOrder"/>.
    /// </summary>
    public enum WorkOrderStatus
    {
        /// <summary>
        /// The work order has been created but not yet approved for production.
        /// </summary>
        Planned,

        /// <summary>
        /// The work order is approved, and necessary materials have been reserved.
        /// </summary>
        MaterialsAllocated,

        /// <summary>
        /// Production is actively underway.
        /// </summary>
        InProgress,

        /// <summary>
        /// Production has been completed successfully.
        /// </summary>
        Completed,

        /// <summary>
        /// The work order has been terminated before completion.
        /// </summary>
        Cancelled,

        /// <summary>
        /// The work order is on hold, pending resolution of an issue.
        /// </summary>
        OnHold
    }
}
