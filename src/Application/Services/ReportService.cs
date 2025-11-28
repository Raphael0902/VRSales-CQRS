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
using AutoMapper;

using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Interfaces;

namespace StorIA.Core.Application.Services
{
    /// <summary>
    /// Implements the IReportService interface to provide report generation functionalities.
    /// </summary>
    public class ReportService : IReportService
    {
        private readonly IMovementReadModelRepository _movementRepository;
        private readonly IMapper _mapper;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReportService"/> class.
        /// </summary>
        /// <param name="movementRepository">The repository for accessing movement read models.</param>
        /// <param name="mapper">The AutoMapper instance for DTO mapping.</param>
        public ReportService(IMovementReadModelRepository movementRepository, IMapper mapper)
        {
            _movementRepository = movementRepository;
            _mapper = mapper;
        }

        /// <summary>
        /// Generates a report of all inventory movements associated with a specific user.
        /// </summary>
        /// <param name="userId">The unique identifier of the user.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a collection of user movements as MovementDto.</returns>
        public async Task<IEnumerable<MovementDto>> GetMovementsByUserReportAsync(Guid userId)
        {
            var movements = await _movementRepository.GetByUserIdAsync(userId);
            return _mapper.Map<IEnumerable<MovementDto>>(movements);
        }
    }
}
