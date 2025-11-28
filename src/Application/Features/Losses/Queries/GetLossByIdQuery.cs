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
using StorIA.Core.Application.DTOs;

namespace StorIA.Core.Application.Features.Losses.Queries;

/// <summary>
/// Represents a query to retrieve a specific loss record by its unique identifier.
/// </summary>
/// <param name="Id">The unique identifier of the loss record to retrieve.</param>
/// <remarks>
/// This query is handled by a MediatR handler that will fetch the corresponding loss record
/// from the read-model data store and map it to a <see cref="LossDto"/>.
/// If no record is found with the given ID, the handler will return null.
/// </remarks>
public record GetLossByIdQuery(Guid Id) : IRequest<LossDto?>;
