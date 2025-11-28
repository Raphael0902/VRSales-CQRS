/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 * Original File Author: Pedro Henrique (phkaiser13)
 *
 * License:
 *   Licensed under the Apache License, Version 2.0 (the "License");
 *   you may not use this file except in compliance with the License.
 *   You may obtain a copy of the License at:
 *       http://www.apache.org/licenses/LICENSE-2.0
 *   This software is distributed on an "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS
 *   OF ANY KIND, either express or implied. See the License for the specific language
 *   governing permissions and limitations under the License.
 *
 * Distribution & Contribution:
 *   This project is open-source and contributions are welcome. Please visit
 *   https://github.com/phkaiser13/Storia-LITE for documentation, issue tracking, and contribution guidelines.
 *
 * SPDX-License-Identifier: Apache-2.0
*/

namespace StorIA.Core.Domain.Enums;

/// <summary>
/// Represents the lifecycle states of a <see cref="StorIA.Core.Domain.Entities.PurchaseOrder"/>.
/// </summary>
public enum PurchaseOrderStatus
{
    /// <summary>
    /// The purchase order is being created and has not yet been submitted for approval.
    /// </summary>
    Draft,

    /// <summary>
    /// The purchase order has been submitted and is awaiting authorization.
    /// </summary>
    PendingApproval,

    /// <summary>
    /// The purchase order has been authorized and sent to the supplier.
    /// </summary>
    Approved,

    /// <summary>
    /// Goods or services are currently being received against this order.
    /// </summary>
    Receiving,

    /// <summary>
    /// The order has been fully received and fulfilled.
    /// </summary>
    Completed,

    /// <summary>
    /// The order has been voided and is no longer valid.
    /// </summary>
    Cancelled
}
