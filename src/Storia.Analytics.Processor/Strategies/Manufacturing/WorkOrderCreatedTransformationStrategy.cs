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
using Storia.Analytics.Processor.Models;

namespace Storia.Analytics.Processor.Strategies.Manufacturing
{
    /// <summary>
    /// Transforms the `WorkOrderCreated` event into an analytical record for production planning analysis.
    /// </summary>
    public class WorkOrderCreatedTransformationStrategy : IEventTransformationStrategy
    {
        /// <inheritdoc/>
        public string EventType => typeof(WorkOrderCreated_v1).Name;

        /// <inheritdoc/>
        /// <remarks>
        /// Creates a record of planned production.
        /// Includes linking to Sales Orders if the production is Make-to-Order.
        /// </remarks>
        public IEnumerable<object> Transform(JsonObject payload)
        {
            var record = new Dictionary<string, object>
            {
                { "WorkOrderId", payload["AggregateId"].GetValue<Guid>() },
                { "TenantId", payload["TenantId"].GetValue<Guid>() },
                { "BOMId", payload["BOMId"].GetValue<Guid>() },
                { "FinishedGoodId", payload["FinishedGoodId"].GetValue<Guid>() },
                { "QuantityToProduce", payload["QuantityToProduce"].GetValue<decimal>() },
                { "DueDate", payload["DueDate"].GetValue<DateTime>() },
                { "Status", payload["InitialStatus"].ToString() },
                { "SalesOrderId", payload["SalesOrderId"]?.GetValue<Guid?>() },
                { "CreatedAt", payload["OccurredOn"].GetValue<DateTime>() }
            };
            return new[] { record };
        }
    }
}
