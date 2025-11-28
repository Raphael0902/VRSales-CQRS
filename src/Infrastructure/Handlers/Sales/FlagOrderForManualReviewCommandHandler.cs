using System.Threading;
using System.Threading.Tasks;

using MediatR;

using Microsoft.Extensions.Logging;

using StorIA.Core.Application.Features.Sales.Commands;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;

namespace StorIA.Infrastructure.Handlers.Sales;

/// <summary>
/// Marks a Sales Order for manual intervention, typically triggered by fraud detection or anomaly analysis.
/// </summary>
public class FlagOrderForManualReviewCommandHandler : IRequestHandler<FlagOrderForManualReviewCommand>
{
    private readonly IAggregateRepository<Order> _orderRepository;
    private readonly ILogger<FlagOrderForManualReviewCommandHandler> _logger;

    /// <summary>
    /// Creates a handler bound to the Order repository.
    /// </summary>
    public FlagOrderForManualReviewCommandHandler(IAggregateRepository<Order> orderRepository, ILogger<FlagOrderForManualReviewCommandHandler> logger)
    {
        _orderRepository = orderRepository;
        _logger = logger;
    }

    /// <inheritdoc />
    /// <remarks>
    /// <para>
    /// <b>State Transition:</b>
    /// Moves the order from 'Pending' (or similar) to 'ManualReview', halting automated processing until resolved.
    /// </para>
    /// </remarks>
    public async Task Handle(FlagOrderForManualReviewCommand request, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(request.OrderId);

        if (order is null)
        {
            _logger.LogError("Order with ID {OrderId} not found.", request.OrderId);
            return;
        }

        order.FlagForManualReview();

        await _orderRepository.SaveAsync(order);

        _logger.LogInformation("Order {OrderId} flagged for manual review.", order.Id);
    }
}
