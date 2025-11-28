using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;

using StorIA.Core.Domain.Events.HRM;
using Storia.Analytics.Processor.Abstractions;

namespace Storia.Analytics.Processor.Strategies.HRM
{
    /// <summary>
    /// Transforms the `PayrollRunFinalized` event into an analytical record for payroll cost analysis.
    /// </summary>
    public class PayrollRunFinalizedTransformationStrategy : IEventTransformationStrategy
    {
        /// <inheritdoc/>
        public string EventType => typeof(PayrollRunFinalized_v1).Name;

        /// <inheritdoc/>
        /// <remarks>
        /// Maps the finalized payroll run details to a flat dictionary structure suitable for dynamic insertion.
        /// Captures total cost, employee count, and payment timing.
        /// </remarks>
        public IEnumerable<object> Transform(JsonObject payload)
        {
            var record = new Dictionary<string, object>
            {
                { "PayrollRunId", payload["AggregateId"].GetValue<Guid>() },
                { "TenantId", payload["TenantId"].GetValue<Guid>() },
                { "PaymentDate", payload["PaymentDate"].GetValue<DateTime>() },
                { "TotalNetPay", payload["TotalNetPay"].GetValue<decimal>() },
                { "EmployeeCount", payload["EmployeeCount"].GetValue<int>() },
                { "FinalizedAt", payload["OccurredOn"].GetValue<DateTime>() }
            };
            return new[] { record };
        }
    }
}
