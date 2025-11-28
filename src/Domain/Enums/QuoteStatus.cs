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
    /// Represents the status of a sales quotation.
    /// </summary>
    public enum QuoteStatus
    {
        /// <summary>
        /// The quote is being prepared and is not yet visible to the customer.
        /// </summary>
        Draft = 1,

        /// <summary>
        /// The quote has been finalized and delivered to the customer.
        /// </summary>
        Sent = 2,

        /// <summary>
        /// The customer has accepted the terms, typically leading to a Sales Order.
        /// </summary>
        Accepted = 3,

        /// <summary>
        /// The customer has declined the quote.
        /// </summary>
        Rejected = 4,

        /// <summary>
        /// The validity period of the quote has elapsed.
        /// </summary>
        Expired = 5
    }
}
