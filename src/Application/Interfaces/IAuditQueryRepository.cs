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
using System.Collections.Generic;
using System.Threading.Tasks;

using StorIA.Core.Application.DTOs.Audit;

namespace StorIA.Core.Application.Interfaces
{
    /// <summary>
    /// Defines the contract for a repository that queries audit logs from a dedicated read store.
    /// </summary>
    public interface IAuditQueryRepository
    {
        /// <summary>
        /// Retrieves a paginated and sorted list of audit logs.
        /// </summary>
        /// <param name="query">The query object containing all filter and pagination parameters.</param>
        /// <returns>A list of audit log DTOs.</returns>
        Task<IEnumerable<AuditLogDto>> GetLogsAsync(Features.Audit.Queries.GetAuditLogsQuery query);
    }
}
