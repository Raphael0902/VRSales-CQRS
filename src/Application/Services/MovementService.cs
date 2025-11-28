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
using System.ComponentModel.DataAnnotations;

using AutoMapper;

using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.DTOs.ReadModels;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Application.Services
{
    /// <summary>
    /// Implements the service for managing stock movements.
    /// </summary>
    public class MovementService : IMovementService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMovementReadModelRepository _movementReadModelRepository;
        private readonly IMapper _mapper;

        /// <summary>
        /// Initializes a new instance of the <see cref="MovementService"/> class.
        /// </summary>
        public MovementService(
            IUnitOfWork unitOfWork,
            IMovementReadModelRepository movementReadModelRepository,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _movementReadModelRepository = movementReadModelRepository;
            _mapper = mapper;
        }

        /// <summary>
        /// Registers a stock checkout (decrease) by invoking the domain logic on the Item aggregate.
        /// </summary>
        public async Task RegisterCheckoutAsync(RegisterMovementRequestDto request)
        {
            var item = await _unitOfWork.Items.GetByIdAsync(request.ItemId);
            if (item == null || item.IsDeleted)
                throw new ValidationException("The specified item was not found.");

            var user = await _unitOfWork.Users.GetByIdAsync(request.UserId);
            if (user == null)
                throw new ValidationException("The specified user was not found.");

            item.DecreaseStock(request.Quantity, request.UserId, request.Observations ?? string.Empty);
            await _unitOfWork.CompleteAsync();
        }

        /// <summary>
        /// Registers a stock check-in (increase) by invoking the domain logic on the Item aggregate.
        /// </summary>
        public async Task RegisterCheckInAsync(RegisterMovementRequestDto request)
        {
            var item = await _unitOfWork.Items.GetByIdAsync(request.ItemId);
            if (item == null || item.IsDeleted)
                throw new ValidationException("The specified item was not found.");

            var user = await _unitOfWork.Users.GetByIdAsync(request.UserId);
            if (user == null)
                throw new ValidationException("The specified user was not found.");

            item.IncreaseStock(request.Quantity, request.UserId, request.Observations ?? string.Empty);
            await _unitOfWork.CompleteAsync();
        }

        public async Task<MovementDto> GetMovementByIdAsync(Guid id)
        {
            var movement = await _movementReadModelRepository.GetByIdAsync(id);
            return _mapper.Map<MovementDto>(movement);
        }

        public async Task<IEnumerable<MovementDto>> GetMovementsByItemIdAsync(Guid itemId)
        {
            var movements = await _movementReadModelRepository.GetByItemIdAsync(itemId);
            return _mapper.Map<IEnumerable<MovementDto>>(movements);
        }

        public async Task<IEnumerable<MovementDto>> GetMovementsByUserIdAsync(Guid userId)
        {
            var movements = await _movementReadModelRepository.GetByUserIdAsync(userId);
            return _mapper.Map<IEnumerable<MovementDto>>(movements);
        }

        public async Task<PagedResult<MovementDto>> GetAllMovementsAsync(QueryParameters queryParams)
        {
            var pagedResult = await _movementReadModelRepository.GetPagedAsync(queryParams);
            var movementsDto = _mapper.Map<IEnumerable<MovementDto>>(pagedResult.Items);
            return new PagedResult<MovementDto>(
                movementsDto,
                pagedResult.TotalCount,
                pagedResult.PageNumber,
                pagedResult.PageSize
            );
        }
    }
}
