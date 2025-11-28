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
    public class RawMaterialsConsumedProjection : IProjection<RawMaterialsConsumed_v1>
    {
        private readonly IReadModelRepository<ItemReadModel> _itemRepository;

        public RawMaterialsConsumedProjection(IReadModelRepository<ItemReadModel> itemRepository)
        {
            _itemRepository = itemRepository;
        }

        public async Task Handle(RawMaterialsConsumed_v1 @event)
        {
            foreach (var material in @event.Materials)
            {
                var item = await _itemRepository.GetByIdAsync(material.ItemId);
                if (item != null)
                {
                    item.StockQuantity -= (int)material.Quantity;
                    await _itemRepository.UpdateAsync(item);
                }
            }
        }
    }
}
