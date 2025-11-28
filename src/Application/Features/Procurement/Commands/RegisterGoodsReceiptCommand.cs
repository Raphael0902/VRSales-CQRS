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
/// Represents a command to register the physical receipt of goods from a supplier against a purchase order.
/// </summary>
/// <param name="PurchaseOrderId">The ID of the purchase order these goods belong to.</param>
/// <param name="PurchaseOrderLineItemId">The specific line item from the purchase order that is being received.</param>
/// <param name="QuantityReceived">The quantity of the item that was physically received.</param>
/// <param name="LotNumber">An optional lot or batch number for the received goods, important for traceability.</param>
/// <param name="Location">An optional identifier for the storage location where the goods were placed (e.g., "Warehouse A, Rack 3").</param>
/// <remarks>
/// This command is a critical step in the procurement process. It confirms the delivery of goods,
/// updates the purchase order's received quantities, and often triggers an increase in inventory stock levels.
/// The handler will create a goods receipt record and return its unique identifier.
/// </remarks>
public record RegisterGoodsReceiptCommand(
    Guid PurchaseOrderId,
    Guid PurchaseOrderLineItemId,
    decimal QuantityReceived,
    string? LotNumber,
    string? Location
) : IRequest<Guid>;
