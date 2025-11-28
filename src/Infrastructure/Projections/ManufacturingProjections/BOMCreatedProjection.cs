/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using StorIA.Core.Domain.Events.Manufacturing;
using StorIA.Infrastructure.Persistence.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StorIA.Infrastructure.Projections;
using StorIA.Core.Application.DTOs.ReadModels;
using StorIA.Core.Domain.ReadModels;

namespace StorIA.Core.Infrastructure.Projections.ManufacturingProjections
{
    public class BOMCreatedProjection : IProjection<BOMCreated_v1>
    {
        private readonly AppDbContext _dbContext;

        public BOMCreatedProjection(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task Handle(BOMCreated_v1 @event)
        {
            var finishedGood = await _dbContext.Set<ItemReadModel>().AsNoTracking()
                .FirstOrDefaultAsync(i => i.Id == @event.FinishedGoodId);

            var readModel = new BillOfMaterialsReadModel
            {
                Id = @event.AggregateId,
                TenantId = @event.TenantId,
                Name = @event.Name,
                Description = @event.Description,
                FinishedGoodId = @event.FinishedGoodId,
                FinishedGoodName = finishedGood?.Name ?? "Unknown Item",
                QuantityProduced = @event.QuantityProduced,
                IsActive = true,
                BOMVersion = 1,
                CreatedAt = @event.CreatedAt,
                UpdatedAt = @event.CreatedAt
            };

            var componentIds = @event.Components.Select(c => c.ItemId).ToList();
            var componentItems = await _dbContext.Set<ItemReadModel>().AsNoTracking()
                .Where(i => componentIds.Contains(i.Id))
                .ToDictionaryAsync(i => i.Id, i => i.Name);

            foreach (var component in @event.Components)
            {
                readModel.Components.Add(new BillOfMaterialsLineItemReadModel
                {
                    Id = Guid.NewGuid(),
                    BillOfMaterialsReadModelId = @event.AggregateId,
                    ItemId = component.ItemId,
                    ItemName = componentItems.GetValueOrDefault(component.ItemId, "Unknown Item"),
                    Quantity = component.Quantity,
                    UnitOfMeasure = component.UnitOfMeasure
                });
            }

            _dbContext.Set<BillOfMaterialsReadModel>().Add(readModel);
            // The ProjectionProcessingService will call SaveChangesAsync.
        }
    }
}
