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
using System.Text.Json.Nodes;

using Storia.Analytics.Processor.Abstractions;
using Storia.Analytics.Processor.Models;

namespace Storia.Analytics.Processor.Strategies.Procurement;

/// <summary>
/// Transforms `SupplierInvoiceRegistered_v1` events into <see cref="FactPayable"/> records.
/// Used for accounts payable aging and cash flow analysis.
/// </summary>
public class SupplierInvoiceRegisteredTransformationStrategy : IEventTransformationStrategy
{
    /// <inheritdoc/>
    public string EventType => "SupplierInvoiceRegistered_v1";

    /// <inheritdoc/>
    /// <remarks>
    /// Extract invoice details, linking them to the original Purchase Order.
    /// </remarks>
    public IEnumerable<object> Transform(JsonObject payload)
    {
        var fact = new FactPayable
        {
            InvoiceId = payload["AggregateId"]!.GetValue<Guid>(),
            TenantId = payload["TenantId"]!.GetValue<Guid>(),
            SupplierId = payload["SupplierId"]!.GetValue<Guid>(),
            PurchaseOrderId = payload["PurchaseOrderId"]!.GetValue<Guid>(),
            InvoiceDate = payload["InvoiceDate"]!.GetValue<DateTime>(),
            DueDate = payload["DueDate"]!.GetValue<DateTime>(),
            TotalAmount = payload["TotalAmount"]!.GetValue<decimal>()
        };

        yield return fact;
    }
}
