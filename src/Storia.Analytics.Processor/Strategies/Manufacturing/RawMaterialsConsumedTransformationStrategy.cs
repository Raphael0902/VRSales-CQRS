/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;

using StorIA.Core.Domain.Events.Manufacturing;
using Storia.Analytics.Processor.Abstractions;

namespace Storia.Analytics.Processor.Strategies.Manufacturing
{
    /// <summary>
    /// Transforms the `RawMaterialsConsumed` event into multiple analytical records.
    /// Supports inventory drawdown analysis and material yield calculations.
    /// </summary>
    public class RawMaterialsConsumedTransformationStrategy : IEventTransformationStrategy
    {
        /// <inheritdoc/>
        public string EventType => typeof(RawMaterialsConsumed_v1).Name;

        /// <inheritdoc/>
        /// <remarks>
        /// Explodes the `Materials` list from the event into individual consumption records (one per material item).
        /// </remarks>
        public IEnumerable<object> Transform(JsonObject payload)
        {
            var workOrderId = payload["AggregateId"].GetValue<Guid>();
            var tenantId = payload["TenantId"].GetValue<Guid>();
            var consumedAt = payload["ConsumedAt"].GetValue<DateTime>();
            var consumedBy = payload["ConsumedByUserId"].GetValue<Guid>();
            var materials = payload["Materials"].Deserialize<List<ConsumedMaterial>>();

            var records = new List<Dictionary<string, object>>();
            if (materials != null)
            {
                foreach (var material in materials)
                {
                    records.Add(new Dictionary<string, object>
                    {
                        { "WorkOrderId", workOrderId },
                        { "TenantId", tenantId },
                        { "ItemId", material.ItemId },
                        { "QuantityConsumed", material.Quantity },
                        { "ConsumedAt", consumedAt },
                        { "ConsumedByUserId", consumedBy }
                    });
                }
            }
            return records;
        }
    }
}
