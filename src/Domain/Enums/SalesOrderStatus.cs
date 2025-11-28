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
namespace StorIA.Core.Domain.Enums
{
    /// <summary>
    /// Represents the lifecycle states of a <see cref="StorIA.Core.Domain.Entities.SalesOrder"/>.
    /// </summary>
    public enum SalesOrderStatus
    {
        /// <summary>
        /// The order has been confirmed but items have not yet been shipped.
        /// </summary>
        PendingShipping,

        /// <summary>
        /// An invoice has been generated for the order.
        /// </summary>
        Billed,

        /// <summary>
        /// The items have been dispatched to the customer.
        /// </summary>
        Shipped,

        /// <summary>
        /// The order has been successfully fulfilled and closed.
        /// </summary>
        Completed,

        /// <summary>
        /// The order has been terminated before fulfillment.
        /// </summary>
        Cancelled,

        /// <summary>
        /// The order requires human intervention (e.g., due to credit limits or stock discrepancies).
        /// </summary>
        RequiresManualReview
    }
}
