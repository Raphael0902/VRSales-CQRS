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

namespace StorIA.Core.Application.Features.Procurement.Commands;

/// <summary>
/// Represents a command to create a new supplier record.
/// </summary>
/// <param name="TenantId">The ID of the tenant that owns this supplier record.</param>
/// <param name="Name">The name of the supplier.</param>
/// <param name="ContactEmail">The primary contact email for the supplier.</param>
/// <param name="PaymentTerms">A description of the payment terms agreed upon with the supplier (e.g., "Net 30").</param>
/// <remarks>
/// This command is used to onboard a new supplier into the system. The handler will create
/// a new <see cref="StorIA.Core.Domain.Entities.Supplier"/> aggregate and persist it.
/// </remarks>
public record CreateSupplierCommand(
    Guid TenantId,
    string Name,
    string ContactEmail,
    string PaymentTerms
) : IRequest<Guid>;
