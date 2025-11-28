using System;
using System.Collections.Generic;

using MediatR;

namespace StorIA.Core.Application.Commands
{
    /// <summary>
    /// Represents a command to increase the stock levels for one or more inventory items.
    /// </summary>
    /// <param name="CorrelationId">A unique identifier to correlate this command with a broader business process (e.g., a purchase order ID or a stock return ID).</param>
    /// <param name="UserId">The ID of the user or system initiating the stock increase.</param>
    /// <param name="LineItems">A list of items and the quantities by which their stock should be increased.</param>
    /// <remarks>
    /// This command is used for inbound stock movements, such as receiving a shipment from a supplier
    /// or processing a customer return. The handler for this command will update the stock levels
    /// for each specified item.
    /// </remarks>
    public record IncreaseStockCommand(
        Guid CorrelationId,
        Guid UserId,
        List<IncreaseStockCommand.StockItem> LineItems) : IRequest
    {
        /// <summary>
        /// Represents a single item within the stock increase command.
        /// </summary>
        /// <param name="ItemId">The unique identifier of the inventory item.</param>
        /// <param name="Quantity">The positive integer quantity to increase the stock by.</param>
        public record StockItem(Guid ItemId, int Quantity);
    }
}
