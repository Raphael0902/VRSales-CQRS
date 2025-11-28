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
using Microsoft.EntityFrameworkCore;

using StorIA.Core.Application.DTOs.ReadModels;
using StorIA.Core.Domain.Enums;
using StorIA.Core.Domain.Events;
using StorIA.Infrastructure.Persistence.EntityFrameworkCore;

namespace StorIA.Infrastructure.Projections.MovementProjections
{
    /// <summary>
    /// Projection to handle the <see cref="StockIncreasedEvent"/> and create a corresponding MovementReadModel.
    /// </summary>
    public class StockIncreasedMovementProjection : IProjection<StockIncreasedEvent>
    {
        private readonly AppDbContext _dbContext;

        public StockIncreasedMovementProjection(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task Handle(StockIncreasedEvent @event)
        {
            var item = await _dbContext.ItemReadModels.AsNoTracking().FirstOrDefaultAsync(i => i.Id == @event.AggregateId);
            var user = await _dbContext.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == @event.UserId);

            if (item == null || user == null)
            {
                // If item or user not found, log or handle the error appropriately.
                // For now, we'll skip creating the movement record.
                return;
            }

            var movement = new MovementReadModel
            {
                Id = Guid.NewGuid(),
                ItemId = item.Id,
                ItemName = item.Name,
                ItemSku = item.Sku,
                UserId = user.Id,
                UserFullName = user.FullName,
                Type = MovementType.Devolucao,
                Quantity = @event.Quantity,
                MovementDate = @event.OccurredOn,
                Observations = @event.Observations,
                TenantId = @event.TenantId
            };

            await _dbContext.MovementReadModels.AddAsync(movement);
            // The ProjectionProcessingService will call SaveChangesAsync.
        }
    }

    /// <summary>
    /// Projection to handle the <see cref="StockDecreasedEvent"/> and create a corresponding MovementReadModel.
    /// </summary>
    public class StockDecreasedMovementProjection : IProjection<StockDecreasedEvent>
    {
        private readonly AppDbContext _dbContext;

        public StockDecreasedMovementProjection(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task Handle(StockDecreasedEvent @event)
        {
            var item = await _dbContext.ItemReadModels.AsNoTracking().FirstOrDefaultAsync(i => i.Id == @event.AggregateId);
            var user = await _dbContext.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == @event.UserId);

            if (item == null || user == null)
            {
                // If item or user not found, log or handle the error appropriately.
                // For now, we'll skip creating the movement record.
                return;
            }

            var movement = new MovementReadModel
            {
                Id = Guid.NewGuid(),
                ItemId = item.Id,
                ItemName = item.Name,
                ItemSku = item.Sku,
                UserId = user.Id,
                UserFullName = user.FullName,
                Type = MovementType.Saida,
                Quantity = @event.Quantity,
                MovementDate = @event.OccurredOn,
                Observations = @event.Observations,
                TenantId = @event.TenantId
            };

            await _dbContext.MovementReadModels.AddAsync(movement);
            // The ProjectionProcessingService will call SaveChangesAsync.
        }
    }
}
