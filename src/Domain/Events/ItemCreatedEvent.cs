using System;

namespace StorIA.Core.Domain.Events
{
    /// <summary>
    /// Event raised when a new item (product or material) is created.
    /// </summary>
    /// <param name="AggregateId">The unique identifier of the item.</param>
    /// <param name="TenantId">The tenant identifier.</param>
    /// <param name="Name">The name of the item.</param>
    /// <param name="Sku">The stock keeping unit (SKU) code.</param>
    /// <param name="InitialQuantity">The initial stock quantity.</param>
    public record ItemCreatedEvent(
        Guid AggregateId,
        Guid TenantId,
        string Name,
        string Sku,
        int InitialQuantity
    ) : DomainEventBase(AggregateId);
}
