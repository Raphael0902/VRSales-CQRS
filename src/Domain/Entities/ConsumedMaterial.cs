/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using System;

namespace StorIA.Core.Domain.Entities
{
    /// <summary>
    /// Represents a quantity of material consumed during production.
    /// </summary>
    /// <param name="ItemId">Foreign key referencing the raw material item.</param>
    /// <param name="Quantity">The quantity consumed.</param>
    public record ConsumedMaterial(Guid ItemId, decimal Quantity);
}
