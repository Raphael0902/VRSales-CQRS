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
using System.Threading;
using System.Threading.Tasks;

using MediatR;

using StorIA.Core.Application.Common.Attributes;
using StorIA.Core.Application.DTOs.Audit;
using StorIA.Core.Application.Features.Audit.Queries;
using StorIA.Core.Application.Interfaces;

namespace StorIA.Infrastructure.Handlers.Audit;

/// <summary>
/// Handles the secure retrieval of audit logs transformed into DTOs.
/// Enforces explicit "audit:read" permission check via attribute.
/// </summary>
[Authorize(Policy = "HasPermission", Permissions = "audit:read")]
public class GetAuditLogsQueryHandler : IRequestHandler<GetAuditLogsQuery, IEnumerable<AuditLogDto>>
{
    private readonly IAuditQueryRepository _auditQueryRepository;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetAuditLogsQueryHandler"/>.
    /// </summary>
    public GetAuditLogsQueryHandler(IAuditQueryRepository auditQueryRepository)
    {
        _auditQueryRepository = auditQueryRepository;
    }

    /// <summary>
    /// Executes the query.
    /// </summary>
    /// <param name="request">The query object.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A list of audit log DTOs.</returns>
    public async Task<IEnumerable<AuditLogDto>> Handle(GetAuditLogsQuery request, CancellationToken cancellationToken)
    {
        return await _auditQueryRepository.GetLogsAsync(request);
    }
}
