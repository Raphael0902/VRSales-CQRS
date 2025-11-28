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

namespace StorIA.Core.Application.Commands
{
    /// <summary>
    /// Represents a command to delete a field definition from a dynamic entity schema.
    /// </summary>
    /// <param name="EntityName">The name of the entity schema from which the field will be removed.</param>
    /// <param name="FieldName">The name of the field to delete.</param>
    /// <remarks>
    /// This command is part of the "Schema-as-a-Service" feature. Its handler is responsible for
    /// locating and permanently removing the specified <see cref="Core.Domain.Entities.FieldDefinition"/>.
    /// Caution should be exercised, as this can lead to data loss if not handled carefully in consuming applications.
    /// </remarks>
    public record DeleteFieldCommand(
        string EntityName,
        string FieldName
    ) : IRequest;
}
