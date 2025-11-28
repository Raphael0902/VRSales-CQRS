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
/// A placeholder request for spend analysis.
/// </summary>
/// <remarks>
/// This record is part of a legacy or alternative implementation namespace and serves as a mock definition.
/// </remarks>
public record GetSpendAnalysisQuery() : IRequest<SpendAnalysisResult>;

/// <summary>
/// Represents the result of a mock spend analysis query.
/// </summary>
public class SpendAnalysisResult
{
    /// <summary>
    /// Gets or sets the total spend amount.
    /// </summary>
    public decimal TotalSpend { get; set; }

    /// <summary>
    /// Gets or sets the number of purchase transactions.
    /// </summary>
    public int NumberOfPurchases { get; set; }
}

/// <summary>
/// A mock handler for the <see cref="GetSpendAnalysisQuery"/>.
/// </summary>
/// <remarks>
/// This handler returns static, hardcoded data for testing or prototyping purposes.
/// It does not interact with any persistence layer.
/// </remarks>
public class GetSpendAnalysisQueryHandler : IRequestHandler<GetSpendAnalysisQuery, SpendAnalysisResult>
{
    /// <summary>
    /// Handles the mock query.
    /// </summary>
    /// <param name="request">The request object.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A predefined <see cref="SpendAnalysisResult"/>.</returns>
    public Task<SpendAnalysisResult> Handle(GetSpendAnalysisQuery request, CancellationToken cancellationToken)
    {
        // MOCK IMPLEMENTATION:
        // Returns static data. Do not use in production.
        var result = new SpendAnalysisResult
        {
            TotalSpend = 12345.67m,
            NumberOfPurchases = 42
        };
        return Task.FromResult(result);
    }
}
