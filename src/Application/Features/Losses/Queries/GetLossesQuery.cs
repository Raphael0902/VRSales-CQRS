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

using MediatR;
using StorIA.Core.Application.DTOs;

namespace StorIA.Core.Application.Features.Losses.Queries;

/// <summary>
/// Represents a query to retrieve a paginated list of loss records.
/// </summary>
/// <remarks>
/// This query is used to fetch a list of all reported losses, with support for pagination.
/// The handler will return a <see cref="PagedResult{T}"/> containing the <see cref="LossDto"/>
/// for the requested page.
/// </remarks>
public class GetLossesQuery : IRequest<PagedResult<LossDto>>
{
    /// <summary>Gets or sets the page number of the result set. Defaults to 1.</summary>
    public int PageNumber { get; set; }

    /// <summary>Gets or sets the number of records per page.</summary>
    public int PageSize { get; set; }
}
