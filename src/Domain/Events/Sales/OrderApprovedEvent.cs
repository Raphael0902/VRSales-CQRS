using System;

namespace StorIA.Core.Domain.Events.Sales;

/// <summary>
/// A domain event that is raised when an order has been successfully approved.
/// </summary>
/// <remarks>
/// This event is typically used for internal order approval workflows.
/// </remarks>
/// <param name="AggregateId">The unique identifier of the approved order.</param>
public record OrderApprovedEvent(Guid AggregateId) : DomainEventBase(AggregateId);
