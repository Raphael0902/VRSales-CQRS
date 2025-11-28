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
    /// Represents a command to update the properties of an existing field definition within a dynamic entity schema.
    /// </summary>
    /// <param name="EntityName">The name of the entity schema containing the field to be updated.</param>
    /// <param name="FieldName">The current name of the field to update.</param>
    /// <param name="IsRequired">The updated value for the 'IsRequired' flag.</param>
    /// <param name="OptionsJson">The updated JSON string for type-specific options.</param>
    /// <param name="ValidationRegex">The updated regular expression for validation.</param>
    /// <param name="DefaultValue">The updated default value for the field.</param>
    /// <remarks>
    /// This command allows for the modification of a <see cref="Core.Domain.Entities.FieldDefinition"/>
    /// as part of the "Schema-as-a-Service" feature. The handler will locate the specified field
    /// and apply the new values. Note that changing a field's name is not supported by this command
    /// and would typically be a more complex migration operation.
    /// </remarks>
    public record UpdateFieldCommand(
        string EntityName,
        string FieldName,
        bool IsRequired,
        string? OptionsJson,
        string? ValidationRegex,
        string? DefaultValue
    ) : IRequest;
}
