using System;

namespace StorIA.Core.Domain.Events
{
    /// <summary>
    /// Event raised when stock quantity is successfully increased.
    /// </summary>
    /// <param name="AggregateId">The unique identifier of the item.</param>
    /// <param name="Quantity">The amount increased.</param>
    /// <param name="UserId">The user who performed the action.</param>
    /// <param name="TenantId">The tenant identifier.</param>
    /// <param name="Observations">Optional notes regarding the increase.</param>
    public record StockIncreasedEvent(
        Guid AggregateId,
        int Quantity,
        Guid UserId,
        Guid TenantId,
        string Observations
    ) : DomainEventBase(AggregateId);
}
