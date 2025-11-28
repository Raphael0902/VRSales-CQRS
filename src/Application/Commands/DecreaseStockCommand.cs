using System;
using System.Collections.Generic;

using MediatR;

namespace StorIA.Core.Application.Commands
{
    /// <summary>
    /// Represents a command to decrease the stock levels for one or more inventory items.
    /// </summary>
    /// <param name="CorrelationId">A unique identifier to correlate this command with a broader business process (e.g., a sales order ID).</param>
    /// <param name="UserId">The ID of the user or system initiating the stock decrease.</param>
    /// <param name="LineItems">A list of items and the quantities by which their stock should be decreased.</param>
    /// <remarks>
    /// This command is used to handle stock adjustments, typically as part of fulfilling an order.
    /// The handler for this command will process each line item, validate that sufficient stock exists,
    /// and update the inventory levels accordingly. This operation must be transactional.
    /// </remarks>
    public record DecreaseStockCommand(
        Guid CorrelationId,
        Guid UserId,
        List<DecreaseStockCommand.StockItem> LineItems) : IRequest
    {
        /// <summary>
        /// Gets or sets a unique identifier for this specific request, used for idempotency.
        /// </summary>
        public Guid RequestId { get; set; }

        /// <summary>
        /// Represents a single item within the stock decrease command.
        /// </summary>
        /// <param name="ItemId">The unique identifier of the inventory item.</param>
        /// <param name="Quantity">The positive integer quantity to decrease the stock by.</param>
        public record StockItem(Guid ItemId, int Quantity);
    }
}
