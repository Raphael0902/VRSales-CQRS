using System;

using MediatR;

namespace StorIA.Core.Application.Features.Sales.Commands;

/// <summary>
/// Represents a command to flag an existing sales order for manual review.
/// </summary>
/// <remarks>
/// This command is used in automated workflows (like fraud detection) to pause order
/// processing and escalate an order for human intervention. The handler for this command
/// will update the order's status to 'PendingManualReview' and may trigger a notification
/// to a review team.
/// </remarks>
public record FlagOrderForManualReviewCommand : IRequest
{
    /// <summary>
    /// Gets the unique identifier of the order to be flagged.
    /// </summary>
    public Guid OrderId { get; init; }
}
