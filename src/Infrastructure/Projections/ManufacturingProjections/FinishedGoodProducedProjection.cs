/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using StorIA.Core.Application.Interfaces.Repositories;
using StorIA.Core.Domain.ReadModels;
using StorIA.Core.Domain.Events.Manufacturing;
using StorIA.Infrastructure.Projections;
using StorIA.Core.Application.DTOs.ReadModels;

namespace StorIA.Core.Infrastructure.Projections.ManufacturingProjections
{
    public class FinishedGoodProducedProjection : IProjection<FinishedGoodProduced_v1>
    {
        private readonly IReadModelRepository<WorkOrderReadModel> _workOrderRepository;
        private readonly IReadModelRepository<ItemReadModel> _itemRepository;

        public FinishedGoodProducedProjection(
            IReadModelRepository<WorkOrderReadModel> workOrderRepository,
            IReadModelRepository<ItemReadModel> itemRepository)
        {
            _workOrderRepository = workOrderRepository;
            _itemRepository = itemRepository;
        }

        public async Task Handle(FinishedGoodProduced_v1 @event)
        {
            var workOrder = await _workOrderRepository.GetByIdAsync(@event.AggregateId);
            if (workOrder != null)
            {
                workOrder.QuantityProduced += @event.QuantityProduced;
                await _workOrderRepository.UpdateAsync(workOrder);
            }

            var item = await _itemRepository.GetByIdAsync(@event.FinishedGoodId);
            if (item != null)
            {
                item.StockQuantity += (int)@event.QuantityProduced;
                await _itemRepository.UpdateAsync(item);
            }
        }
    }
}
