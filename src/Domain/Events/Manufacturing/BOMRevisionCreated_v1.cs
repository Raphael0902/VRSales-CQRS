/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using StorIA.Core.Domain.Attributes;
using StorIA.Core.Domain.Entities;
using StorIA.Core.Domain.Events;

namespace StorIA.Core.Domain.Events.Manufacturing;

/// <summary>
/// Event raised when a new version/revision of an existing Bill of Materials is created.
/// </summary>
/// <param name="AggregateId">The unique identifier of the BOM.</param>
/// <param name="NewVersion">The new version number.</param>
/// <param name="Components">The updated list of components.</param>
/// <param name="RevisionDate">The date of the revision.</param>
[EventVersion(1)]
public record BOMRevisionCreated_v1(
    Guid AggregateId,
    int NewVersion,
    List<BillOfMaterialsLineItem> Components,
    DateTime RevisionDate
) : IDomainEvent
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
