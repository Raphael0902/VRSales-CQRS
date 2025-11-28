using System;
using System.Threading;
using System.Threading.Tasks;

using MediatR;

using StorIA.Core.Application.Commands;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Application.Sales.Handlers
{
    public class CancelSalesOrderCommandHandler : IRequestHandler<CancelSalesOrderCommand>
    {
        private readonly IAggregateRepository<SalesOrder> _repository;

        public CancelSalesOrderCommandHandler(IAggregateRepository<SalesOrder> repository)
        {
            _repository = repository;
        }

        public async Task Handle(CancelSalesOrderCommand request, CancellationToken cancellationToken)
        {
            var salesOrder = await _repository.GetByIdAsync(request.SalesOrderId);

            if (salesOrder == null || salesOrder.Id == Guid.Empty)
            {
                // If the order doesn't exist, we can't cancel it.
                // In a saga, this might mean we just continue, as the state is already "cancelled".
                return;
            }

            salesOrder.Cancel(request.UserId, "Cancelled due to saga compensation.");
            await _repository.SaveAsync(salesOrder);
        }
    }
}
