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
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;

using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;

namespace StorIA.Infrastructure.Persistence.EntityFrameworkCore.Repositories
{
    /// <summary>
    /// Implements the IWorkflowRepository interface for data access to Workflow entities.
    /// Manages the definition and state of business process workflows.
    /// </summary>
    public class WorkflowRepository : IWorkflowRepository
    {
        private readonly AppDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="WorkflowRepository"/> class.
        /// </summary>
        /// <param name="context">The database context.</param>
        public WorkflowRepository(AppDbContext context)
        {
            _context = context;
        }

        /// <inheritdoc />
        public async Task<Workflow?> GetByIdAsync(Guid id)
        {
            return await _context.Workflows.FindAsync(id);
        }

        /// <inheritdoc />
        public async Task AddAsync(Workflow entity)
        {
            await _context.Workflows.AddAsync(entity);
        }

        /// <inheritdoc />
        public void Update(Workflow entity)
        {
            _context.Workflows.Update(entity);
        }

        /// <summary>
        /// Asynchronously finds workflows that match the specified predicate.
        /// </summary>
        /// <param name="predicate">The condition to filter workflows.</param>
        /// <returns>A collection of matching Workflow entities.</returns>
        public async Task<IEnumerable<Workflow>> FindAsync(Expression<Func<Workflow, bool>> predicate)
        {
            return await _context.Workflows
                                 .Where(predicate)
                                 .ToListAsync();
        }
    }
}
