/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;

using StorIA.Core.Domain.Events.Manufacturing;
using Storia.Analytics.Processor.Abstractions;

namespace Storia.Analytics.Processor.Strategies.Manufacturing
{
    /// <summary>
    /// Transforms the `FinishedGoodProduced` event into an analytical record for production output analysis.
    /// </summary>
    public class FinishedGoodProducedTransformationStrategy : IEventTransformationStrategy
    {
        /// <inheritdoc/>
        public string EventType => typeof(FinishedGoodProduced_v1).Name;

        /// <inheritdoc/>
        /// <remarks>
        /// Captures production quantities and timing for OEE (Overall Equipment Effectiveness) calculations.
        /// </remarks>
        public IEnumerable<object> Transform(JsonObject payload)
        {
            var record = new Dictionary<string, object>
            {
                { "WorkOrderId", payload["AggregateId"].GetValue<Guid>() },
                { "TenantId", payload["TenantId"].GetValue<Guid>() },
                { "FinishedGoodId", payload["FinishedGoodId"].GetValue<Guid>() },
                { "QuantityProduced", payload["QuantityProduced"].GetValue<decimal>() },
                { "ProducedAt", payload["ProducedAt"].GetValue<DateTime>() },
                { "ProducedByUserId", payload["ProducedByUserId"].GetValue<Guid>() }
            };
            return new[] { record };
        }
    }
}
