using System;

namespace StorIA.Core.Domain.Events
{
    /// <summary>
    /// Event raised when an item's stock level falls below the configured threshold.
    /// </summary>
    /// <remarks>
    /// Can be used to trigger automated reordering or alerts.
    /// </remarks>
    /// <param name="ItemId">The unique identifier of the item.</param>
    /// <param name="CurrentQuantity">The current quantity available in stock.</param>
    public record ItemStockBelowThresholdEvent(Guid ItemId, int CurrentQuantity) : DomainEventBase(ItemId);
}
