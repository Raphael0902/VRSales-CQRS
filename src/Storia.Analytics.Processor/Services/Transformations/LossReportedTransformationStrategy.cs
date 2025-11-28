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
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;

using StorIA.Core.Domain.Events.Losses;
using Storia.Analytics.Processor.Abstractions;
using Storia.Analytics.Processor.Models;

namespace Storia.Analytics.Processor.Services.Transformations;

/// <summary>
/// Strategy for transforming `LossReported_v1` domain events into `FactLoss` analytical records.
/// </summary>
public class LossReportedTransformationStrategy : IEventTransformationStrategy
{
    /// <inheritdoc/>
    public string EventType => "LossReported_v1";

    /// <inheritdoc/>
    /// <remarks>
    /// Deserializes the JSON payload into a <see cref="LossReported_v1"/> object and maps it to <see cref="FactLoss"/>.
    /// </remarks>
    public IEnumerable<object> Transform(JsonObject payload)
    {
        var @event = payload.Deserialize<LossReported_v1>(new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        if (@event != null)
        {
            var factLoss = new FactLoss
            {
                LossId = @event.AggregateId,
                TenantId = @event.TenantId,
                Description = @event.Description,
                Amount = @event.Amount,
                DateOfLoss = @event.DateOfLoss,
                ReportedBy = @event.ReportedBy,
                OccurredOn = @event.OccurredOn
            };
            yield return factLoss;
        }
    }
}
