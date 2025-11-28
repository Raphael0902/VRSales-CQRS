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

namespace StorIA.Storia.Analytics.Api.Application.Features.Procurement;

/// <summary>
/// A placeholder request for payables aging.
/// </summary>
/// <remarks>
/// This record is part of a legacy or alternative implementation namespace and serves as a mock definition.
/// </remarks>
public record GetPayablesAgingQuery() : IRequest<PayablesAgingResult>;

/// <summary>
/// Represents the result of a mock payables aging query.
/// </summary>
public class PayablesAgingResult
{
    /// <summary>
    /// Gets or sets the total open payables amount.
    /// </summary>
    public decimal TotalOpenPayables { get; set; }

    /// <summary>
    /// Gets or sets the total count of invoices.
    /// </summary>
    public int NumberOfInvoices { get; set; }
}

/// <summary>
/// A mock handler for the <see cref="GetPayablesAgingQuery"/>.
/// </summary>
/// <remarks>
/// This handler returns static, hardcoded data for testing or prototyping purposes.
/// It does not interact with any persistence layer.
/// </remarks>
public class GetPayablesAgingQueryHandler : IRequestHandler<GetPayablesAgingQuery, PayablesAgingResult>
{
    /// <summary>
    /// Handles the mock query.
    /// </summary>
    /// <param name="request">The request object.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A predefined <see cref="PayablesAgingResult"/>.</returns>
    public Task<PayablesAgingResult> Handle(GetPayablesAgingQuery request, CancellationToken cancellationToken)
    {
        // MOCK IMPLEMENTATION:
        // Returns static data. Do not use in production.
        var result = new PayablesAgingResult
        {
            TotalOpenPayables = 9876.54m,
            NumberOfInvoices = 12
        };
        return Task.FromResult(result);
    }
}
