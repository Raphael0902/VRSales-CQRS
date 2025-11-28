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
    /// Categorizes a financial account within the Chart of Accounts.
    /// </summary>
    public enum AccountType
    {
        /// <summary>
        /// Resources owned by the business that have future economic value (e.g., Cash, Inventory).
        /// </summary>
        Asset = 1,

        /// <summary>
        /// Obligations to outside parties (e.g., Accounts Payable, Loans).
        /// </summary>
        Liability = 2,

        /// <summary>
        /// The residual interest in the assets of the entity after deducting liabilities (e.g., Retained Earnings).
        /// </summary>
        Equity = 3,

        /// <summary>
        /// Income earned from normal business operations (e.g., Sales).
        /// </summary>
        Revenue = 4,

        /// <summary>
        /// Costs incurred in the process of earning revenue (e.g., Rent, Wages).
        /// </summary>
        Expense = 5
    }
}
