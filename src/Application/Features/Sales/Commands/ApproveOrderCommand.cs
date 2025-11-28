using System;

using MediatR;

namespace StorIA.Core.Application.Features.Sales.Commands;

/// <summary>
/// Represents a command to approve a sales order, moving it to the next stage of processing.
/// </summary>
/// <remarks>
/// This command is a key part of the order fulfillment workflow. It is often triggered
/// automatically by a fraud check or inventory allocation process, but can also be
/// initiated manually. The handler for this command will update the order's status to 'Approved'
/// and may publish an `OrderApproved` event to trigger subsequent processes like shipment.
/// </remarks>
public record ApproveOrderCommand : IRequest
{
    /// <summary>
    /// Gets the unique identifier of the order to be approved.
    /// </summary>
    public Guid OrderId { get; init; }
}
