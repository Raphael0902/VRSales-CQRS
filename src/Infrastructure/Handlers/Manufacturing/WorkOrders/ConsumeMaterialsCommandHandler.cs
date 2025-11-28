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
    /// Handles the consumption of raw materials during the production process.
    /// </summary>
    public class ConsumeMaterialsCommandHandler : IRequestHandler<ConsumeMaterialsCommand>
    {
        private readonly IAggregateRepository<WorkOrder> _repository;
        private readonly IUserResolverService _userResolver;

        /// <summary>
        /// Creates a handler bound to the work order repository.
        /// </summary>
        public ConsumeMaterialsCommandHandler(IAggregateRepository<WorkOrder> repository, IUserResolverService userResolver)
        {
            _repository = repository;
            _userResolver = userResolver;
        }

        /// <inheritdoc />
        /// <remarks>
        /// <para>
        /// <b>Side Effects:</b>
        /// <list type="bullet">
        /// <item>Decrements stock for the specified raw materials.</item>
        /// <item>Records usage history on the Work Order aggregate.</item>
        /// </list>
        /// </para>
        /// </remarks>
        public async Task Handle(ConsumeMaterialsCommand request, CancellationToken cancellationToken)
        {
            var workOrder = await _repository.GetByIdAsync(request.WorkOrderId);
            if (workOrder == null)
            {
                return;
            }

            var userId = _userResolver.GetUserId();
            workOrder.ConsumeRawMaterials(request.Materials, userId);

            await _repository.SaveAsync(workOrder);
        }
    }
}
