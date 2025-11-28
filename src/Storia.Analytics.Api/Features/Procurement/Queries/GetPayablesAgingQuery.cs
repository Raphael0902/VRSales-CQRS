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
using StorIA.Storia.Analytics.Api.Models;

namespace StorIA.Storia.Analytics.Api.Features.Procurement.Queries;

/// <summary>
/// Represents a request to retrieve the accounts payable aging report.
/// </summary>
/// <remarks>
/// This query fetches a snapshot of outstanding payables categorized by time buckets (e.g., 0-30, 31-60 days).
/// It typically uses the current date as the 'as-of' date unless otherwise specified in the implementation.
/// </remarks>
public class GetPayablesAgingQuery : IRequest<PayablesAgingDto>;
