/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;

using StorIA.Core.Domain.Events.HRM;
using Storia.Analytics.Processor.Abstractions;

namespace Storia.Analytics.Processor.Strategies.HRM
{
    /// <summary>
    /// Transforms the `EmployeeHired` event into an analytical record for headcount and recruitment analysis.
    /// </summary>
    public class EmployeeHiredTransformationStrategy : IEventTransformationStrategy
    {
        /// <inheritdoc/>
        public string EventType => typeof(EmployeeHired_v1).Name;

        /// <inheritdoc/>
        /// <remarks>
        /// Creates a dimensional record for the new employee.
        /// Sets `IsActive` to true by default upon hiring.
        /// </remarks>
        public IEnumerable<object> Transform(JsonObject payload)
        {
            var record = new Dictionary<string, object>
            {
                { "EmployeeId", payload["AggregateId"].GetValue<Guid>() },
                { "TenantId", payload["TenantId"].GetValue<Guid>() },
                { "FirstName", payload["FirstName"].GetValue<string>() },
                { "LastName", payload["LastName"].GetValue<string>() },
                { "Email", payload["Email"].GetValue<string>() },
                { "Position", payload["Position"].GetValue<string>() },
                { "HireDate", payload["HireDate"].GetValue<DateTime>() },
                { "IsActive", true },
                { "StartDate", payload["OccurredOn"].GetValue<DateTime>() }
            };
            return new[] { record };
        }
    }
}
