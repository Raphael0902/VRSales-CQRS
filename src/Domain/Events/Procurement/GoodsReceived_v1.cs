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
using StorIA.Core.Domain.Attributes;
using StorIA.Core.Domain.Events;

namespace StorIA.Core.Domain.Events.Procurement;

/// <summary>
/// Represents the event when goods associated with a purchase order line item are received.
/// </summary>
/// <param name="AggregateId">The ID of the GoodsReceipt aggregate.</param>
/// <param name="TenantId">The tenant identifier.</param>
/// <param name="PurchaseOrderId">The associated purchase order ID.</param>
/// <param name="PurchaseOrderLineItemId">The specific line item ID being received.</param>
/// <param name="QuantityReceived">The quantity of the item received.</param>
/// <param name="ReceivedDate">The date and time of receipt.</param>
/// <param name="ReceivedBy">The identifier of the user who received the goods.</param>
/// <param name="LotNumber">The lot number, if applicable.</param>
/// <param name="Location">The storage location where the goods were placed.</param>
[EventVersion(1)]
public record GoodsReceived_v1(
    Guid AggregateId,
    Guid TenantId,
    Guid PurchaseOrderId,
    Guid PurchaseOrderLineItemId,
    decimal QuantityReceived,
    DateTime ReceivedDate,
    Guid ReceivedBy,
    string? LotNumber,
    string? Location
) : IDomainEvent
{
    public Guid EventId { get; init; } = Guid.NewGuid();
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
}
