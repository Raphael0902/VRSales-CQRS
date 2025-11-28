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
using StorIA.Core.Domain.Events;
using StorIA.Core.Domain.Events.Financials;
using StorIA.Core.Domain.Snapshots;

namespace StorIA.Core.Domain.Entities
{
    /// <summary>
    /// Represents a General Ledger account within a tenant's Chart of Accounts.
    /// </summary>
    /// <remarks>
    /// Acts as an Aggregate Root for account management events.
    /// Accounts classify financial transactions into categories like Assets, Liabilities, Revenue, etc.
    /// </remarks>
    public class Account : AggregateRoot
    {
        /// <summary>
        /// Gets the identifier of the tenant that owns this account.
        /// </summary>
        public Guid TenantId { get; private set; }

        /// <summary>
        /// Gets the display name of the account.
        /// </summary>
        public string Name { get; private set; } = null!;

        /// <summary>
        /// Gets the unique code representing the account in the chart (e.g., "1.0.0").
        /// </summary>
        public string Code { get; private set; } = null!;

        /// <summary>
        /// Gets the financial classification of the account.
        /// </summary>
        public AccountType Type { get; private set; }

        /// <summary>
        /// Gets the optional identifier of the parent account for hierarchical structures.
        /// </summary>
        public Guid? ParentAccountId { get; private set; }

        /// <summary>
        /// Gets a value indicating whether the account is available for new transactions.
        /// </summary>
        public bool IsActive { get; private set; }

        /// <summary>
        /// Required by infrastructure for object reconstruction.
        /// </summary>
        public Account() { }

        /// <summary>
        /// Creates a new active account in the Chart of Accounts.
        /// </summary>
        /// <param name="tenantId">The tenant scope.</param>
        /// <param name="name">The account name.</param>
        /// <param name="code">The account code.</param>
        /// <param name="type">The account type.</param>
        /// <param name="parentAccountId">The parent account ID, if any.</param>
        /// <returns>A new <see cref="Account"/> instance with the <see cref="AccountCreated"/> event applied.</returns>
        public static Account Create(Guid tenantId, string name, string code, AccountType type, Guid? parentAccountId)
        {
            var account = new Account();
            var id = Guid.NewGuid();
            account.ApplyChange(new AccountCreated(id, tenantId, name, code, type, parentAccountId, true));
            return account;
        }

        /// <inheritdoc />
        protected override void When(IDomainEvent @event)
        {
            switch (@event)
            {
                case AccountCreated e:
                    Id = e.AggregateId;
                    TenantId = e.TenantId;
                    Name = e.Name;
                    Code = e.Code;
                    Type = e.Type;
                    ParentAccountId = e.ParentAccountId;
                    IsActive = e.IsActive;
                    break;
            }
        }

        /// <inheritdoc />
        public override Snapshot? CreateSnapshot()
        {
            // Snapshotting strategy not currently implemented for Account.
            return null;
        }

        /// <inheritdoc />
        public override void RestoreFromSnapshot(Snapshot? snapshot)
        {
            // Snapshotting strategy not currently implemented for Account.
        }
    }
}
