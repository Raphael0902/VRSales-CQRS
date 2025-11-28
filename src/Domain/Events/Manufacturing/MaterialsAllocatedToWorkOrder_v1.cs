/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using StorIA.Core.Domain.Attributes;
using StorIA.Core.Domain.Events;

namespace StorIA.Core.Domain.Events.Manufacturing;

/// <summary>
/// Event raised when materials are successfully allocated (reserved) for a work order.
/// </summary>
/// <param name="AggregateId">The unique identifier of the work order.</param>
[EventVersion(1)]
public record MaterialsAllocatedToWorkOrder_v1(Guid AggregateId) : IDomainEvent
{
    /// <summary>
    /// Gets the unique identifier of the event.
    /// </summary>
    public Guid EventId { get; init; } = Guid.NewGuid();

    /// <summary>
    /// Gets the UTC timestamp when the event occurred.
    /// </summary>
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
}
