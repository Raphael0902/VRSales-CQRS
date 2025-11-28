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
using StorIA.Core.Domain.Attributes;
using StorIA.Core.Domain.Events;

namespace StorIA.Core.Domain.Events.Procurement;

/// <summary>
/// Event raised when a specific line item within a purchase order is received.
/// </summary>
/// <remarks>
/// Tracks partial or full receipt of ordered goods. Used to update inventory and order status.
/// </remarks>
/// <param name="AggregateId">The unique identifier of the purchase order.</param>
/// <param name="PurchaseOrderLineItemId">The identifier of the specific line item.</param>
/// <param name="QuantityReceived">The quantity that was physically received and accepted.</param>
[EventVersion(1)]
public record PurchaseOrderLineReceived_v1(
    Guid AggregateId,
    Guid PurchaseOrderLineItemId,
    decimal QuantityReceived
) : DomainEventBase(AggregateId);
