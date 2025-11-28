/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using StorIA.Core.Application.Interfaces.Repositories;
using StorIA.Core.Domain.ReadModels;
using StorIA.Core.Domain.Events.Manufacturing;
using StorIA.Infrastructure.Projections;
using StorIA.Core.Domain.Enums;
using StorIA.Core.Application.DTOs.ReadModels;

namespace StorIA.Core.Infrastructure.Projections.ManufacturingProjections
{
    public class WorkOrderCreatedProjection : IProjection<WorkOrderCreated_v1>
    {
        private readonly IReadModelRepository<WorkOrderReadModel> _workOrderRepository;
        private readonly IReadModelRepository<BillOfMaterialsReadModel> _bomRepository;
        private readonly IReadModelRepository<ItemReadModel> _itemRepository;

        public WorkOrderCreatedProjection(
            IReadModelRepository<WorkOrderReadModel> workOrderRepository,
            IReadModelRepository<BillOfMaterialsReadModel> bomRepository,
            IReadModelRepository<ItemReadModel> itemRepository)
        {
            _workOrderRepository = workOrderRepository;
            _bomRepository = bomRepository;
            _itemRepository = itemRepository;
        }

        public async Task Handle(WorkOrderCreated_v1 @event)
        {
            var bom = await _bomRepository.GetByIdAsync(@event.BOMId);
            var finishedGood = await _itemRepository.GetByIdAsync(@event.FinishedGoodId);

            var readModel = new WorkOrderReadModel
            {
                Id = @event.AggregateId,
                TenantId = @event.TenantId,
                WorkOrderNumber = @event.WorkOrderNumber,
                BOMId = @event.BOMId,
                BOMName = bom?.Name ?? "N/A",
                FinishedGoodId = @event.FinishedGoodId,
                FinishedGoodName = finishedGood?.Name ?? "N/A",
                QuantityToProduce = @event.QuantityToProduce,
                QuantityProduced = 0,
                DueDate = @event.DueDate,
                Status = WorkOrderStatus.Planned,
                SalesOrderId = @event.SalesOrderId,
                CreatedAt = @event.OccurredOn
            };

            await _workOrderRepository.AddAsync(readModel);
        }
    }
}
