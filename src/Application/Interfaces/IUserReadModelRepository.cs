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
using System.Threading.Tasks;

using StorIA.Core.Application.Interfaces.Repositories;
using StorIA.Core.Domain.ReadModels;

namespace StorIA.Core.Application.Interfaces
{
    /// <summary>
    /// Defines the contract for a repository that manages UserReadModel data.
    /// It provides standard data access methods via IReadModelRepository and
    /// includes user-specific queries.
    /// </summary>
    public interface IUserReadModelRepository : IReadModelRepository<UserReadModel>
    {
        /// <summary>
        /// Finds a user read model by their email address.
        /// </summary>
        /// <param name="email">The email of the user to find.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the UserReadModel if found; otherwise, null.</returns>
        Task<UserReadModel?> GetByEmailAsync(string email);
    }
}
