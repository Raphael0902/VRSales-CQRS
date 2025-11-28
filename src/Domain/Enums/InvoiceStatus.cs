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
    /// Represents the lifecycle states of an <see cref="StorIA.Core.Domain.Entities.Invoice"/>.
    /// </summary>
    public enum InvoiceStatus
    {
        /// <summary>
        /// The invoice is being created and has not been finalized.
        /// Changes are still permitted.
        /// </summary>
        Draft,

        /// <summary>
        /// The invoice has been finalized and sent to the customer.
        /// It is now an active financial obligation.
        /// </summary>
        Issued,

        /// <summary>
        /// The full amount of the invoice has been received.
        /// </summary>
        Paid,

        /// <summary>
        /// The invoice has been voided and is no longer valid.
        /// </summary>
        Cancelled,

        /// <summary>
        /// The payment due date has passed without full payment.
        /// </summary>
        Overdue
    }
}
