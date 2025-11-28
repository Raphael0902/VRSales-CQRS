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

using MediatR;

using StorIA.Core.Domain.Enums;

namespace StorIA.Core.Application.Financials.Commands
{
    /// <summary>
    /// Represents a command to create a new financial account in the chart of accounts.
    /// </summary>
    /// <param name="TenantId">The ID of the tenant for which the account is being created.</param>
    /// <param name="Name">The human-readable name of the account.</param>
    /// <param name="Code">The unique accounting code for the account.</param>
    /// <param name="Type">The type of account (e.g., Asset, Liability).</param>
    /// <param name="ParentAccountId">The optional ID of a parent account, for creating a hierarchical chart of accounts.</param>
    /// <remarks>
    /// This command is used to define new accounts in the general ledger. The handler will create a
    /// new <see cref="Core.Domain.Entities.Account"/> aggregate and persist it.
    /// </remarks>
    public record CreateAccountCommand(
        Guid TenantId,
        string Name,
        string Code,
        AccountType Type,
        Guid? ParentAccountId
    ) : IRequest<Guid>;
}
