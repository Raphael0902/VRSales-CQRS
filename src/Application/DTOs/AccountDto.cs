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
using System;

using StorIA.Core.Domain.Enums;

namespace StorIA.Core.Application.DTOs
{
    /// <summary>
    /// Represents a Data Transfer Object for a financial account.
    /// </summary>
    /// <remarks>
    /// This record is used to transfer account information between the application layers and to the client.
    /// It is often populated from a denormalized read model that is updated by a projection.
    /// The properties are `init`-only to promote immutability after creation.
    /// </remarks>
    public record AccountDto
    {
        /// <summary>Gets the unique identifier for the account.</summary>
        public Guid Id { get; init; }

        /// <summary>Gets the identifier of the tenant that owns this account.</summary>
        public Guid TenantId { get; init; }

        /// <summary>Gets the human-readable name of the account (e.g., "Cash", "Accounts Receivable").</summary>
        public string Name { get; init; } = string.Empty;

        /// <summary>Gets the unique code or number for the account, used for accounting references.</summary>
        public string Code { get; init; } = string.Empty;

        /// <summary>Gets the type of the account (e.g., Asset, Liability, Equity).</summary>
        public AccountType Type { get; init; }

        /// <summary>Gets the ID of the parent account for creating hierarchical charts of accounts. Null for top-level accounts.</summary>
        public Guid? ParentAccountId { get; init; }

        /// <summary>Gets a value indicating whether the account is currently active and can be used in transactions.</summary>
        public bool IsActive { get; init; }

        /// <summary>Gets the current calculated balance of the account. This value is typically calculated by a projection.</summary>
        public decimal CurrentBalance { get; init; }
    }
}
