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
using System.Collections.Generic;
using MediatR;
using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Application.Features.Procurement.Commands;

/// <summary>
/// Represents a command to create a new purchase order.
/// </summary>
/// <param name="TenantId">The ID of the tenant creating the purchase order.</param>
/// <param name="SupplierId">The ID of the supplier the order is being placed with.</param>
/// <param name="LineItems">A collection of line items detailing the products and quantities being ordered.</param>
/// <remarks>
/// This command initiates the procurement process by creating a new purchase order. The handler
/// will create a <see cref="PurchaseOrder"/> aggregate, persist it with a 'Pending' status,
/// and return its unique identifier.
/// </remarks>
public record CreatePurchaseOrderCommand(
    Guid TenantId,
    Guid SupplierId,
    IEnumerable<PurchaseOrderLineItem> LineItems
) : IRequest<Guid>;
