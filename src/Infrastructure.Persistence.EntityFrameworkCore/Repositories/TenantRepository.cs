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

using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities.Aggregates;

namespace StorIA.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>
/// Concrete implementation of the <see cref="ITenantRepository"/> using Entity Framework Core.
/// Manages the persistence of <see cref="Tenant"/> entities.
/// </summary>
public class TenantRepository : Repository<Tenant>, ITenantRepository
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TenantRepository"/> class.
    /// </summary>
    /// <param name="context">The database context.</param>
    public TenantRepository(AppDbContext context) : base(context)
    {
    }
}
