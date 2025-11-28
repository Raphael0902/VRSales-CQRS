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
using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Interfaces;

namespace StorIA.Core.Application.Services
{
    /// <summary>
    /// Implements the service that provides data for the Dashboard.
    /// </summary>
    public class DashboardService : IDashboardService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMovementReadModelRepository _movementRepository;

        public DashboardService(IUnitOfWork unitOfWork, IMovementReadModelRepository movementRepository)
        {
            _unitOfWork = unitOfWork;
            _movementRepository = movementRepository;
        }

        /// <summary>
        /// Asynchronously retrieves the core statistics for the application dashboard.
        /// </summary>
        /// <returns>A task that represents the asynchronous operation. The task result contains a <see cref="DashboardStatsDto"/> with the statistics.</returns>
        public async Task<DashboardStatsDto> GetDashboardStatisticsAsync()
        {
            var today = DateTime.UtcNow.Date;
            var tomorrow = today.AddDays(1);

            // Execute all count queries in parallel to optimize response time.
            var totalItemsTask = _unitOfWork.Items.CountAsync();
            var activeUsersTask = _unitOfWork.Users.CountActiveAsync();
            var movementsTodayTask = _movementRepository.CountByDateRangeAsync(today, tomorrow);

            // Await the completion of all concurrent tasks.
            await Task.WhenAll(totalItemsTask, activeUsersTask, movementsTodayTask);

            // Assemble the DTO with the results from the completed tasks.
            var stats = new DashboardStatsDto
            {
                TotalItemsCount = totalItemsTask.Result,
                ActiveUsersCount = activeUsersTask.Result,
                MovementsTodayCount = movementsTodayTask.Result
            };

            return stats;
        }
    }
}
