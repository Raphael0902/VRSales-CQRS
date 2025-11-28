using System.Threading;
using System.Threading.Tasks;

using MediatR;

using Microsoft.Extensions.Logging;

using StorIA.Core.Application.Features.Sales.Commands;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;

namespace StorIA.Infrastructure.Handlers.Sales;

/// <summary>
/// Handles the approval of a Sales Order, moving it to the next stage in the fulfillment pipeline.
/// </summary>
public class ApproveOrderCommandHandler : IRequestHandler<ApproveOrderCommand>
{
    private readonly ILogger<ApproveOrderCommandHandler> _logger;
    private readonly IAggregateRepository<Order> _orderRepository;

    /// <summary>
    /// Creates a handler bound to the Order repository.
    /// </summary>
    public ApproveOrderCommandHandler(ILogger<ApproveOrderCommandHandler> logger, IAggregateRepository<Order> orderRepository)
    {
        _logger = logger;
        _orderRepository = orderRepository;
    }

    /// <inheritdoc />
    /// <remarks>
    /// <para>
    /// <b>Idempotency:</b>
    /// If the order is already approved, the domain entity logic should ensure this is a no-op
    /// or raise a specific event indicating idempotency was handled.
    /// </para>
    /// </remarks>
    public async Task Handle(ApproveOrderCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Handling ApproveOrderCommand for OrderId: {OrderId}", request.OrderId);

        // 1. Load
        var order = await _orderRepository.GetByIdAsync(request.OrderId);

        if (order == null)
        {
            _logger.LogWarning("Order with ID {OrderId} not found. Cannot approve.", request.OrderId);
            return;
        }

        // 2. Domain Action (State Transition)
        order.Approve();

        // 3. Persist (Append Event)
        await _orderRepository.SaveAsync(order);

        _logger.LogInformation("Order {OrderId} has been approved successfully.", request.OrderId);
    }
}
