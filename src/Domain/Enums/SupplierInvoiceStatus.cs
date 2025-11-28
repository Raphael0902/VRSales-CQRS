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
    /// Represents the status of a <see cref="StorIA.Core.Domain.Entities.SupplierInvoice"/>.
    /// </summary>
    public enum SupplierInvoiceStatus
    {
        /// <summary>
        /// The invoice has been registered in the system but not yet processed.
        /// </summary>
        Registered,

        /// <summary>
        /// The invoice is awaiting authorization for payment.
        /// </summary>
        PendingApproval,

        /// <summary>
        /// The invoice has been authorized for payment.
        /// </summary>
        Approved,

        /// <summary>
        /// The invoice has been fully paid.
        /// </summary>
        Paid,

        /// <summary>
        /// The invoice is under dispute with the supplier.
        /// </summary>
        Disputed,

        /// <summary>
        /// The invoice has been voided.
        /// </summary>
        Cancelled
    }
}
