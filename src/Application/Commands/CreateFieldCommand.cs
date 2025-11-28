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
using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Application.Commands
{
    /// <summary>
    /// Represents a command to create a new field definition within a dynamic entity schema.
    /// </summary>
    /// <param name="EntityName">The name of the entity schema to which this field will be added.</param>
    /// <param name="Name">The name of the new field. Must be unique within the entity.</param>
    /// <param name="Type">The data type of the field (e.g., String, Number, Boolean).</param>
    /// <param name="IsRequired">A flag indicating whether this field must have a value.</param>
    /// <param name="ParentId">For nested fields (e.g., in an Object or Array), the ID of the parent field.</param>
    /// <param name="OptionsJson">A JSON string containing type-specific options (e.g., for an Enum type, the list of possible values).</param>
    /// <param name="ValidationRegex">A regular expression string for server-side validation of the field's value.</param>
    /// <param name="DefaultValue">A default value for the field, represented as a string.</param>
    /// <remarks>
    /// This command is part of the "Schema-as-a-Service" feature, allowing tenants to extend
    /// their data models dynamically. The handler for this command will create a new
    /// <see cref="FieldDefinition"/> and associate it with the appropriate <see cref="EntitySchema"/>.
    /// </remarks>
    public record CreateFieldCommand(
        string EntityName,
        string Name,
        DataType Type,
        bool IsRequired,
        Guid? ParentId,
        string? OptionsJson,
        string? ValidationRegex,
        string? DefaultValue
    ) : IRequest<Guid>;
}
