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

using StorIA.Core.Application.DTOs;

namespace StorIA.Core.Application.Interfaces.Repositories
{
    public interface IReadModelRepository<TReadModel> where TReadModel : class
    {
        Task<TReadModel?> GetByIdAsync(Guid id);
        Task AddAsync(TReadModel entity);
        Task UpdateAsync(TReadModel entity);
        Task DeleteAsync(Guid id);
        Task<IEnumerable<TReadModel>> FindAsync(Expression<Func<TReadModel, bool>> predicate);
        Task<PagedResult<TReadModel>> GetAllPagedAsync(int pageNumber, int pageSize);
    }
}
