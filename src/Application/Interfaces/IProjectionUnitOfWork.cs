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

namespace StorIA.Core.Application.Interfaces
{
    /// <summary>
    /// Defines a unit of work for read model projections.
    /// This abstracts the process of committing changes to the read model store,
    /// allowing for different persistence technologies (e.g., EF Core, NoSQL)
    /// to be used by the projection handlers.
    /// </summary>
    public interface IProjectionUnitOfWork
    {
        /// <summary>
        /// Asynchronously commits all changes made within this unit of work
        /// to the underlying read model data store.
        /// </summary>
        /// <returns>A task that represents the asynchronous commit operation.</returns>
        Task CompleteAsync();
    }
}
