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

using Microsoft.EntityFrameworkCore;

using StorIA.Core.Application.Interfaces;

namespace StorIA.Infrastructure.Persistence.EntityFrameworkCore.Repositories
{
    /// <summary>
    /// Concrete implementation of the <see cref="IFieldValueRepository"/> using Entity Framework Core.
    /// Manages the persistence of values for dynamic fields.
    /// </summary>
    public class FieldValueRepository : IFieldValueRepository
    {
        private readonly AppDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="FieldValueRepository"/> class.
        /// </summary>
        /// <param name="context">The database context.</param>
        public FieldValueRepository(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Checks if a field definition is currently in use by any field value.
        /// </summary>
        /// <param name="fieldDefinitionId">The unique identifier of the field definition.</param>
        /// <returns>
        /// A task returning <c>true</c> if the field definition is in use; otherwise, <c>false</c>.
        /// </returns>
        /// <remarks>
        /// This check is typically performed before deleting a field definition to ensure data integrity.
        /// </remarks>
        public async Task<bool> IsFieldDefinitionInUse(Guid fieldDefinitionId)
        {
            return await _context.FieldValues
                .AnyAsync(fv => fv.FieldDefinitionId == fieldDefinitionId);
        }
    }
}
