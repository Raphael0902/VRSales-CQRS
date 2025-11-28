/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 * Original File Author: Pedro Henrique (phkaiser13)
 *
 * License:
 *   Licensed under the Apache License, Version 2.0 (the "License");
 *   you may not use this file except in compliance with the License.
 *   You may obtain a copy of the License at:
 *       http://www.apache.org/licenses/LICENSE-2.0
 *   This software is distributed on an "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS
 *   OF ANY KIND, either express or implied. See the License for the specific language 
 *   governing permissions and limitations under the License.
 *
 * Distribution & Contribution:
 *   This project is open-source and contributions are welcome. Please visit 
 *   https://github.com/phkaiser13/Storia-LITE for documentation, issue tracking, and contribution guidelines.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using System;
using System.Threading.Tasks;

using StorIA.Core.Application.Common.Interfaces;
using StorIA.Core.Application.DTOs.ReadModels;
using StorIA.Core.Domain.Events;
using StorIA.Infrastructure.Persistence.EntityFrameworkCore;

namespace StorIA.Infrastructure.Projections.ItemProjections
{
    public class ItemCreatedProjection : IProjection<ItemCreatedEvent>
    {
        private readonly AppDbContext _context;
        private readonly ICacheService _cache;

        public ItemCreatedProjection(AppDbContext context, ICacheService cache)
        {
            _context = context;
            _cache = cache;
        }

        public async Task Handle(ItemCreatedEvent @event)
        {
            var readModel = new ItemReadModel
            {
                Id = @event.AggregateId,
                TenantId = @event.TenantId,
                Name = @event.Name,
                Sku = @event.Sku,
                StockQuantity = @event.InitialQuantity,
                CreatedAt = @event.OccurredOn,
                UpdatedAt = @event.OccurredOn
            };

            _context.ItemReadModels.Add(readModel);
            await _context.SaveChangesAsync();

            var cacheKey = $"item::{@event.AggregateId}";
            await _cache.SetAsync(cacheKey, readModel, TimeSpan.FromMinutes(5));
        }
    }
}
