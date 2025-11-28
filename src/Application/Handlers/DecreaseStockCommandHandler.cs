using System;
using System.Threading;
using System.Threading.Tasks;

using MassTransit;

using MediatR;

using StorIA.Core.Application.Commands;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;
using StorIA.Core.Domain.Events;

namespace StorIA.Core.Application.Handlers
{
    /// <summary>
    /// Handles the <see cref="DecreaseStockCommand"/> to decrease the stock level of inventory items.
    /// </summary>
    /// <remarks>
    /// This handler is part of a saga that orchestrates order fulfillment. It iterates through the
    /// items in the command, loads each corresponding <see cref="Item"/> aggregate, and invokes
    /// the domain method to decrease the stock.
    ///
    /// Upon successful completion, it publishes a <see cref="StockDecreased"/> event to notify the
    /// saga that the stock allocation was successful. If any part of the process fails (e.g., an item
    /// is not found or there is insufficient stock), it catches the exception and publishes a
    /// <see cref="DecreaseStockFailed"/> event, allowing the saga to initiate a compensating action.
    /// </remarks>
    public class DecreaseStockCommandHandler : IRequestHandler<DecreaseStockCommand>
    {
        private readonly IAggregateRepository<Item> _itemRepository;
        private readonly IPublishEndpoint _publishEndpoint;

        public DecreaseStockCommandHandler(IAggregateRepository<Item> itemRepository, IPublishEndpoint publishEndpoint)
        {
            _itemRepository = itemRepository;
            _publishEndpoint = publishEndpoint;
        }

        public async Task Handle(DecreaseStockCommand request, CancellationToken cancellationToken)
        {
            try
            {
                foreach (var lineItem in request.LineItems)
                {
                    var item = await _itemRepository.GetByIdAsync(lineItem.ItemId);
                    if (item == null || item.Id == Guid.Empty)
                    {
                        throw new InvalidOperationException($"Item with ID {lineItem.ItemId} not found.");
                    }
                    string observation = $"Sale from Order {request.CorrelationId}";
                    item.DecreaseStock(lineItem.Quantity, request.UserId, observation);
                    await _itemRepository.SaveAsync(item);
                }

                // Notify the saga that stock has been successfully decreased.
                await _publishEndpoint.Publish(new StockDecreased(request.CorrelationId), cancellationToken);
            }
            catch (Exception ex)
            {
                // Notify the saga that the stock decrease operation failed.
                await _publishEndpoint.Publish(new DecreaseStockFailed(request.CorrelationId, ex.Message), cancellationToken);
            }
        }
    }
}
