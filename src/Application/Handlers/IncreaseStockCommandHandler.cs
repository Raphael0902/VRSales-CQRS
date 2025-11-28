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
    /// Handles the <see cref="IncreaseStockCommand"/> to increase the stock level of inventory items.
    /// </summary>
    /// <remarks>
    /// This handler is typically used as a compensating action in a saga. For example, if a later
    /// step in an order fulfillment process fails (e.g., payment fails), this handler is called
    /// to return the previously allocated stock back to inventory. It iterates through the items,
    /// loads the aggregate, and calls the domain method to increase the stock.
    ///
    /// Upon success, it publishes a <see cref="StockIncreased"/> event to signal the saga that
    /// the compensation was successful. If it fails, it logs a critical error, as failure of a
    /// compensating action often requires manual intervention.
    /// </remarks>
    public class IncreaseStockCommandHandler : IRequestHandler<IncreaseStockCommand>
    {
        private readonly IAggregateRepository<Item> _itemRepository;
        private readonly IPublishEndpoint _publishEndpoint;

        public IncreaseStockCommandHandler(IAggregateRepository<Item> itemRepository, IPublishEndpoint publishEndpoint)
        {
            _itemRepository = itemRepository;
            _publishEndpoint = publishEndpoint;
        }

        public async Task Handle(IncreaseStockCommand request, CancellationToken cancellationToken)
        {
            try
            {
                foreach (var lineItem in request.LineItems)
                {
                    var item = await _itemRepository.GetByIdAsync(lineItem.ItemId);
                    if (item != null && item.Id != Guid.Empty)
                    {
                        string observation = $"Stock increase due to failed sale from Order {request.CorrelationId}";
                        item.IncreaseStock(lineItem.Quantity, request.UserId, observation);
                        await _itemRepository.SaveAsync(item);
                    }
                }

                await _publishEndpoint.Publish(new StockIncreased(request.CorrelationId), cancellationToken);
            }
            catch (Exception ex)
            {
                // If compensation fails, this is a critical error that requires manual intervention.
                // We log it and do not publish a failure event to avoid an infinite compensation loop.
                Console.WriteLine($"FATAL: Failed to compensate stock for order {request.CorrelationId}. Reason: {ex.Message}");
            }
        }
    }
}
