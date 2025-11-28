/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using MediatR;
using StorIA.Core.Application.Features.Manufacturing.WorkOrders.Commands;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;

namespace StorIA.Infrastructure.Handlers.Manufacturing.WorkOrders
{
    /// <summary>
    /// Processes the completion of a manufacturing step, recording the production of finished goods.
    /// </summary>
    public class ProduceFinishedGoodsCommandHandler : IRequestHandler<ProduceFinishedGoodsCommand>
    {
        private readonly IAggregateRepository<WorkOrder> _repository;
        private readonly IUserResolverService _userResolver;

        /// <summary>
        /// Creates a handler bound to the work order repository and user context.
        /// </summary>
        public ProduceFinishedGoodsCommandHandler(IAggregateRepository<WorkOrder> repository, IUserResolverService userResolver)
        {
            _repository = repository;
            _userResolver = userResolver;
        }

        /// <inheritdoc />
        /// <remarks>
        /// <para>
        /// <b>Contract:</b>
        /// <list type="bullet">
        /// <item>Requires an existing Work Order.</item>
        /// <item>Updates the Work Order status and inventory levels.</item>
        /// <item>Idempotent operation (re-processing the same quantity is prevented by domain logic if properly implemented).</item>
        /// </list>
        /// </para>
        /// </remarks>
        public async Task Handle(ProduceFinishedGoodsCommand request, CancellationToken cancellationToken)
        {
            var workOrder = await _repository.GetByIdAsync(request.WorkOrderId);
            if (workOrder == null)
            {
                // Fail-safe: Returns silently if work order is missing to avoid retries on invalid data.
                return;
            }

            var userId = _userResolver.GetUserId();

            // Domain behavior encapsulation
            workOrder.ProduceFinishedGoods(request.QuantityProduced, request.UnitOfMeasure, userId);

            await _repository.SaveAsync(workOrder);
        }
    }
}
