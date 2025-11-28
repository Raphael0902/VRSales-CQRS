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
using MediatR;
using StorIA.Core.Domain.ReadModels;

namespace StorIA.Core.Application.Features.Procurement.Queries;

/// <summary>
/// Represents a query to retrieve a specific supplier's details by their unique identifier.
/// </summary>
/// <param name="Id">The unique identifier of the supplier to retrieve.</param>
/// <remarks>
/// This query is used to fetch the complete details of a single supplier, which are returned
/// as a <see cref="SupplierReadModel"/>. This read model is a denormalized projection suitable
/// for display. If no supplier is found with the given ID, the handler will return null.
/// </remarks>
public record GetSupplierByIdQuery(Guid Id) : IRequest<SupplierReadModel?>;
