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
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Application.Interfaces
{
    /// <summary>
    /// Defines the contract for a Workflow repository.
    /// </summary>
    public interface IWorkflowRepository
    {
        /// <summary>
        /// Gets a workflow by its unique identifier.
        /// </summary>
        /// <param name="id">The workflow ID.</param>
        /// <returns>The workflow entity or null if not found.</returns>
        Task<Workflow?> GetByIdAsync(Guid id);

        /// <summary>
        /// Adds a new workflow to the repository.
        /// </summary>
        /// <param name="entity">The workflow to add.</param>
        Task AddAsync(Workflow entity);

        /// <summary>
        /// Updates an existing workflow in the repository.
        /// </summary>
        /// <param name="entity">The workflow to update.</param>
        void Update(Workflow entity);

        /// <summary>
        /// Finds workflows based on a predicate.
        /// </summary>
        /// <param name="predicate">The expression to filter workflows.</param>
        /// <returns>A collection of workflows that match the predicate.</returns>
        Task<IEnumerable<Workflow>> FindAsync(Expression<Func<Workflow, bool>> predicate);
    }
}
